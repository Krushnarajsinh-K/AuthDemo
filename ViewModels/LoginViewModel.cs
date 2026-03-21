using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using AuthDemo.Domain.Models;
using System.Security;

namespace AuthDemo.ViewModels
{
    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}

//for Authentication

//[Key]
//[Column("PermissionID")]
//public int PermissionId { get; set; }

//[StringLength(100)]
//[Unicode(false)]
//public string? PermissionName { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? CreatedAt { get; set; }

//public int? CreatedBy { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? ModifiedAt { get; set; }

//public int? ModifiedBy { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? DeletedAt { get; set; }

//[InverseProperty("Permission")]
//public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();





//[Key]
//[Column("RolePermissionID")]
//public int RolePermissionId { get; set; }

//[Column("RoleID")]
//public int? RoleId { get; set; }

//[Column("PermissionID")]
//public int? PermissionId { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? CreatedAt { get; set; }

//public int? CreatedBy { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? ModifiedAt { get; set; }

//public int? ModifiedBy { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? DeletedAt { get; set; }

//[ForeignKey("PermissionId")]
//[InverseProperty("RolePermissions")]
//public virtual Permission? Permission { get; set; }

//[ForeignKey("RoleId")]
//[InverseProperty("RolePermissions")]
//public virtual Role? Role { get; set; }




//[Key]
//[Column("RoleID")]
//public int RoleId { get; set; }

//[StringLength(100)]
//[Unicode(false)]
//public string? RoleName { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? CreatedAt { get; set; }

//public int? CreatedBy { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? ModifiedAt { get; set; }

//public int? ModifiedBy { get; set; }

//[Column(TypeName = "datetime")]
//public DateTime? DeletedAt { get; set; }

//[InverseProperty("Role")]
//public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();