namespace InventoryManagement.WebApi.Models.Users;

public class UserUpdateModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public long RoleId { get; set; }
    public DateTime DateOfBirth { get; set; }
}