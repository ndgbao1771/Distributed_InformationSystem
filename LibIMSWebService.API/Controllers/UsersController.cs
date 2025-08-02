 
using AutoMapper;
using LibIMSWebService.Application.DTOs.Requests;
using LibIMSWebService.Application.DTOs.Responses;
using LibIMSWebService.Data;
using LibIMSWebService.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibIMSWebService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<UsersController> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Get all users with pagination
        /// </summary>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10, max: 100)</param>
        /// <returns>Paginated list of users</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<UserDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<UserDto>>> GetUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                // Validate pagination parameters
                pageNumber = Math.Max(1, pageNumber);
                pageSize = Math.Min(100, Math.Max(1, pageSize));

                // Get from database
                var query = _context.Users.AsNoTracking();
                var totalRecords = await query.CountAsync();

                var users = await query
                    .OrderBy(u => u.Name)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);

                var response = new PagedResponse<UserDto>
                {
                    Data = userDtos,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    Success = true,
                    Message = "Users retrieved successfully"
                };

                _logger.LogInformation("Retrieved {Count} users from database for page {PageNumber}",
                    users.Count, pageNumber);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving users",
                    Errors = new List<string>
        {
            ex.GetType().Name,
            ex.Message,
            ex.StackTrace ?? "No stack trace"
        }
                });
            }

        }

        /// <summary>
        /// Get a user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BaseResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BaseResponse<UserDto>>> GetUser(int id)
        {
            try
            {
                // Get from database
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found", id);
                    return NotFound(new BaseResponse
                    {
                        Success = false,
                        Message = "User not found"
                    });
                }

                var userDto = _mapper.Map<UserDto>(user);

                _logger.LogInformation("User {UserId} retrieved from database", id);

                return Ok(new BaseResponse<UserDto>
                {
                    Data = userDto,
                    Success = true,
                    Message = "User retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {UserId}", id);
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving the user"
                });
            }
        }

 
        [HttpPost]
        [ProducesResponseType(typeof(BaseResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BaseResponse<UserDto>>> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                // Check if username or email already exists
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Name == request.Name || u.Email == request.Email);

                if (existingUser != null)
                {
                    var errorMessage = existingUser.Name == request.Name
                        ? "Username already exists"
                        : "Email already exists";

                    return BadRequest(new BaseResponse
                    {
                        Success = false,
                        Message = errorMessage
                    });
                }

                // Create new user
                var user = _mapper.Map<User>(request);

                // Hash password (implement proper password hashing)
                user.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var userDto = _mapper.Map<UserDto>(user);

                _logger.LogInformation("User {UserId} created successfully", user.Id);

                return CreatedAtAction(nameof(GetUser), new { id = user.Id },
                    new BaseResponse<UserDto>
                    {
                        Data = userDto,
                        Success = true,
                        Message = "User created successfully"
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving users",
                    Errors = new List<string>
        {
            ex.GetType().Name,
            ex.Message,
            ex.StackTrace ?? "No stack trace"
        }
                });
            }

        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="request">User update request</param>
        /// <returns>Updated user details</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(BaseResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
 
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new BaseResponse
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            // ✅ Gán trực tiếp từ request
            user.Name = request.Name;
            user.Email = request.Email;
            user.RoleId = request.RoleId;
            user.IsActive = request.IsActive;
            user.Phone = request.Phone;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);

            return Ok(new BaseResponse<UserDto>
            {
                Success = true,
                Message = "User updated successfully",
                Data = userDto
            });
        }



        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BaseResponse>> DeleteUser(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found for deletion", id);
                    return NotFound(new BaseResponse
                    {
                        Success = false,
                        Message = "User not found"
                    });
                }

                // ✅ Soft delete: Set IsActive = false
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} soft-deleted (IsActive = false)", id);

                return Ok(new BaseResponse
                {
                    Success = true,
                    Message = "User deleted (soft) successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the user"
                });
            }
        }


        /// <summary>
        /// Search users by username or email
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <param name="pageNumber">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paginated search results</returns>
        [HttpGet("search")]
        [ProducesResponseType(typeof(PagedResponse<UserDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<UserDto>>> SearchUsers(
            [FromQuery] string searchTerm,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(new BaseResponse
                    {
                        Success = false,
                        Message = "Search term is required"
                    });
                }

                pageNumber = Math.Max(1, pageNumber);
                pageSize = Math.Min(100, Math.Max(1, pageSize));

                var query = _context.Users
                    .AsNoTracking()
                    .Where(u => u.Name.Contains(searchTerm)  );

                var totalRecords = await query.CountAsync();

                var users = await query
                    .OrderBy(u => u.Email)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);

                var response = new PagedResponse<UserDto>
                {
                    Data = userDtos,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    Success = true,
                    Message = "Search completed successfully"
                };

                _logger.LogInformation("Search for '{SearchTerm}' returned {Count} users",
                    searchTerm, users.Count);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users with term '{SearchTerm}'", searchTerm);
                return StatusCode(500, new BaseResponse
                {
                    Success = false,
                    Message = "An error occurred while searching users"
                });
            }
        }
    }
}