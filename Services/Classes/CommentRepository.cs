using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Classes
{
    public class CommentRepository : Interface.ICommentRepository
    {
        Data.ApplicationDbContext _db;
        public CommentRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }

        public bool Accept(int commentid)
        {
            try
            {
              Models.Tables._Comments comment= _db.Tbl_Comments_.Find(commentid);
                comment.Accept = true;
                _db.SaveChanges();
                return true;

            }
            catch 
            {

                throw;
            }
        }

        public List<Models.Tables._Comments> List(string op, string[] input)
        {
            try
            {
                int ID_P = 0;
                if(input!=null)
                    ID_P= int.Parse(input[0]);
                List<Models.Tables._Comments> List = new List<Models.Tables._Comments>();
                switch (op)
                {
                    case "GetComment":
                        List = _db.Tbl_Comments_.Where(a => a.ID_P == ID_P && a.Answer.Answer_id == null && a.Accept).Include(a => a.Answer).Include(a => a.User).ToList();
                        break;
                    case "GetAllComment":
                        List = _db.Tbl_Comments_.Where(a => a.ID_P == ID_P && a.Answer_id == null).Include(a => a.Answer).Include(a => a.User).ToList();
                        break;

                    case "GetAnswerComment":
                        int idAnswer = int.Parse(input[1]);
                        List = _db.Tbl_Comments_.Where(a => a.ID_P == ID_P && a.Answer_id == idAnswer).Include(a => a.Answer).Include(a => a.User).ToList();
                        break;

                        
                    default:
                        break;
                }
                return List;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public bool Save(Models.Tables._Comments viewModel)
        {
            try
            {
                _db.Add(viewModel);
                _db.SaveChanges();
                return true;
            }
            catch 
            {

                throw;
            }
        }
    }
}
