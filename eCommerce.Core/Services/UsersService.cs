using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;

internal class UsersService : IUsersService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    public UsersService(IUserRepository userRepository,IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<UserDTO?> GetUserByUserID(Guid userID)
    {
        ApplicationUser? user = await _userRepository.GetUserByUserID(userID);
       return _mapper.Map<UserDTO>(user);
        
    }

    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);
        if (user == null)
        {
            return null;
        }
        return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "token" };

    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {

        var user = _mapper.Map<ApplicationUser>(registerRequest);

        ApplicationUser? registeredUser = await _userRepository.AddUser(user);
        if (registeredUser == null) 
        {
            return null;
        }

        return _mapper.Map<AuthenticationResponse>(registeredUser) with { Success =true ,Token ="token"};
    }
}
