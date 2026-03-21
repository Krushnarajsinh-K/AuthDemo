namespace AuthDemo.ViewModels
{
    public class RoleWithPermissionsViewModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }

        public List<int> SelectedPermissionIds { get; set; } = new List<int>();
        public List<PermissionViewModel> Permissions { get; set; } = new List<PermissionViewModel>();
    }
}
