using MakShop.Domain.Core.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakShop.Domain.Core.Contract.AppService;

public interface ICatalogAppService
{
    Task<HomePageDto> GetHomePageAsync();
}