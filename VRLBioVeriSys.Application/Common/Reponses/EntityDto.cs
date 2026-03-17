
using VRLBioVeriSys.Domain.Shared.Interfaces;

namespace VRLBioVeriSys.Application.Contract.Common
{
    public class EntityDto<Tkey> : IEntity<Tkey>
    {
        public Tkey Id { get; set; }
        public DateTimeOffset DateCreated { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DateUpdated { get; set; }
        public DateTimeOffset DateDeleted { get; set; }
        public Guid CreaatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
