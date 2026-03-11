using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Interface
{
    public interface ICommentRepository
    {
        List<Models.Tables._Comments> List(string op, string[] input);
        bool Save(Models.Tables._Comments viewModel);
        bool Accept(int commentid);
    }
}
