using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record DtoProductPresentation(string Name, int Price, string Description, string Image, DtoCategoryPresentation CategoryName);
}
