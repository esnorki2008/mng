public class UserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public void AddUser(User user)
    {
        _userRepository.SaveUser(user);
    }
    public User GetUser(int id)
    {
        return _userRepository.GetUserById(id);
    }
}