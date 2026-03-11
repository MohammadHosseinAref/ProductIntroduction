using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Components
{
    public class MenueSiteViewComponent : ViewComponent
    {
        Services.IUnitOfWork _UOW;
        public MenueSiteViewComponent(Services.IUnitOfWork UOW)
        {
            this._UOW = UOW;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Models.Tables._Menue> Menues = _UOW.Menue.List("AllWithGrandFatherAndFatherAndSubCategory",null);
            return await Task.FromResult((IViewComponentResult)View("MenueSiteVC", Menues));
        }
    }
}
