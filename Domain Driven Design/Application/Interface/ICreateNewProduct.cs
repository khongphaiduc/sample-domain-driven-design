using Domain_Driven_Design.Application.DTOS;

namespace Domain_Driven_Design.Application.Interface
{
    public interface ICreateNewProduct
    {
        void Handle(RequestNewProducts request);

    }
}
