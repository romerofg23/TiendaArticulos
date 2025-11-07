using System;
using System.Collections.Generic;

namespace EL
{
    public class Result
    {
        public bool Correct { get; set; }
        public string ErrorMessage { get; set; }
        public Exception Ex { get; set; }
        public object Object { get; set; }
        public List<object> Objects { get; set; }

        //public Result()
        //{
        //    Correct = false;
        //    Message = string.Empty;
        //    Objects = new List<object>();
        //}
    }
}
