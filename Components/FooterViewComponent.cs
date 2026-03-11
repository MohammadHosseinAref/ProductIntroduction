using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Components
{
    public class FooterViewComponent : ViewComponent
    {
        Services.IUnitOfWork _UOW;
        public FooterViewComponent(Services.IUnitOfWork UOW)
        {
            this._UOW = UOW;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Models.Tables._Menue> Menues = _UOW.Menue.List("Take5ForFooter", null);
            return await Task.FromResult((IViewComponentResult)View("FooterVC", Menues));
        }
    }
}
