
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VRLBioVeriSys.Domain.Shared.Interfaces;

namespace VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

public abstract class BaseEntity<TKey> :  IEntity<TKey>
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Required]
    public TKey Id { get; set; }
    public DateTimeOffset DateCreated { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DateUpdated { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset DateDeleted { get; set; } = DateTimeOffset.UtcNow;
    public Guid CreatedBy { get; set; }
    public Guid UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    protected BaseEntity(TKey id) => Id = id;
    protected BaseEntity()
    {
    }
}