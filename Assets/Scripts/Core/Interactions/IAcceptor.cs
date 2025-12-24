namespace Core.Interactions
{
    public interface IAcceptor
    {
        public void Visit(IVisitor visitor){}
    }
}