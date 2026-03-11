using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Components
{
    public class MenueViewComponent : ViewComponent
    {
        public MenueViewComponent()
        {

        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
         //   var ListName = db.TblName.ToList();
            return await Task.FromResult((IViewComponentResult)View("MenueVC"));
        }
    }
}
