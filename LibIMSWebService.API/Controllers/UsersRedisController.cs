using AutoMapper;
using LibIMSWebService.Application.DTOs.Requests;
using LibIMSWebService.Application.DTOs.Responses;
using LibIMSWebService.Data;
using LibIMSWebService.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace LibIMSWebService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersRedisController : ControllerBase
    {
        private readonly IDatabase _redisDb;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UsersRedisController> _logger;

        public UsersRedisController(IConnectionMultiplexer redis, ApplicationDbContext context, IMapper mapper, ILogger<UsersRedisController> logger)
        {
            _redisDb = redis.GetDatabase();
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("{id?}")]
        [ProducesResponseType(typeof(BaseResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse<List<UserDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BaseResponse>> GetUserFromRedis([FromRoute] int? id = 0)
        {
            try
            {
                // ✅ Nếu id = null hoặc id = 0 --> trả về toàn bộ danh sách
                if (id == null || id == 0)
                {
                    var dbUsers = await _context.Users.AsNoTracking().ToListAsync();
                    var userDtos = _mapper.Map<List<UserDto>>(dbUsers);

                    foreach (var users in dbUsers)
                    {
                        var cacheKey = $"user:{users.Id}";
                        var cacheValue = JsonSerializer.Serialize(users);
                        await _redisDb.StringSetAsync(cacheKey, cacheValue, TimeSpan.FromMinutes(30));
                    }

                    return Ok(new BaseResponse<List<UserDto>>
                    {
                        Data = userDtos,
                        Success = true,
                        Message = "All users retrieved and cached successfully"
                    });
                }

                // ✅ Trường hợp có id khác 0
                var key = $"user:{id}";
                var redisValue = await _redisDb.StringGetAsync(key);

                User? user;
                if (redisValue.HasValue)
                {
                    user = JsonSerializer.Deserialize<User>(redisValue);
                    _logger.LogInformation("User {UserId} retrieved from Redis", id);
                }
                else
                {
                    user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                    if (user == null)
                    {
                        _logger.LogWarning("User {UserId} not found in database", id);
                        return NotFound(new BaseResponse
                        {
                            Success = false,
                            Message = "User not found"
                        });
                    }

                    var serialized = JsonSerializer.Serialize(user);
                    await _redisDb.StringSetAsync(key, serialized, TimeSpan.FromMinutes(30));
                    _logger.LogInformation("User {UserId} loaded from database and cached to Redis", id);
                }

                var userDto = _mapper.Map<UserDto>(user);

                return Ok(new BaseResponse<UserDto>
                {
                    Data = userDto,
                    Success = true,
                    Message = "User retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {UserId} from Redis", id);
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving the user",
                    Errors = new List<string> { ex.GetType().Name, ex.Message }
                });
            }
        }


        [HttpGet("search")]
        [ProducesResponseType(typeof(BaseResponse<List<UserDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<BaseResponse<List<UserDto>>>> SearchUsersFromRedis([FromQuery] string keyword = "")

        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = ""; // Treat as match all
                }

                var server = _redisDb.Multiplexer.GetServer(_redisDb.Multiplexer.GetEndPoints()[0]);
                var keys = server.Keys(pattern: "user:*").ToArray();
                var matchedUsers = new List<UserDto>();

                foreach (var key in keys)
                {
                    var value = await _redisDb.StringGetAsync(key);
                    if (!value.HasValue) continue;

                    var user = JsonSerializer.Deserialize<User>(value);
                    if (user != null &&
                        (string.IsNullOrWhiteSpace(keyword) ||
                         user.Name?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true ||
                         user.Email?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true))
                    {
                        matchedUsers.Add(_mapper.Map<UserDto>(user));
                    }
                }

                return Ok(new BaseResponse<List<UserDto>>
                {
                    Success = true,
                    Message = $"Found {matchedUsers.Count} users matching '{keyword}'",
                    Data = matchedUsers
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users in Redis with keyword: {Keyword}", keyword);
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while searching users in Redis",
                    Errors = new List<string> { ex.GetType().Name, ex.Message }
                });
            }
        }
    }
}