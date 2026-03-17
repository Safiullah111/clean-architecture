namespace VRLBioVeriSys.Domain.Shared.Interfaces;

public interface IEntity<Tkey>
{
    Tkey Id { get; }
}
