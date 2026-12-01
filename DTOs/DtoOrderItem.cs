using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record DtoOrderItemForOrder(int ProductId, int Quantity);
    public record DtoOrderItemPresentation(DtoProductPresentation Product, int Quantity);
}