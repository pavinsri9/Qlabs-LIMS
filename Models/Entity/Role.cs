using System.ComponentModel.DataAnnotations;
using Qlabs.Models.Common;
using Microsoft.AspNetCore.SignalR;

namespace Qlabs.API.Models.Entites;

public class Role : BaseEntity
{
    public int RoleId {get; set;} 
    public required string RoleName{get; set;} 
    public bool IsActive {get; set;} = true;
}