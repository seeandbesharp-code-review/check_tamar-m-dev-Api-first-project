using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record DtoOrderPresentation(DtoUser User, DateOnly Date, int Sum, List<DtoOrderItemPresentation> OrderItems);
    public record DtoOrderForCreate(int UserId, DateOnly Date, int Sum, List<DtoOrderItemForOrder> OrderItems);
}
