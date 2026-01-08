using Domain_Driven_Design.Domain.Aggregate;

namespace Domain_Driven_Design.Domain.Interface
{
    public interface IProductRepository
    {
        Task Add(ProductAggregate product);     // tầng repository chiển khai thêm mới map Model Product (Table Product trong Database) với ProductAggregate
                                              
    }
}
