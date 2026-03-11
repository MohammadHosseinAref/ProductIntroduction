using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ProductIntroduction.Services.Interface
{
    public interface IPostsRepository
    {
        bool Add(Models.Tables._Posts viewmodel);
        bool Update(Models.Tables._Posts  viewmodel);
        List<Models.Tables._Posts> getList(Extensions.Enums.Post.TypeGetPost typeGetPost, string[] input);
        bool Delet(int id,string path);
        bool AddSee(int id);
    }
}
