using Core.Model;

namespace Core.Interactions
{
    public interface IVisitor
    {
        public void Accept(PhysicEntityModel entity){}
    }
}