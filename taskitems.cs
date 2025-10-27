using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace todolibrary
{
    internal class taskitems
    {
        private int taskid;
        private string title;
        private string description;
        private DateTime duedate;
        private bool iscompleted;

        public int Id { get { return taskid; } set { taskid = value; } }
        public string Title { get { return title; } set { title = value; } }

        public string Description { get { return description; } set { description = value; } }

        public DateTime DueDate { get { return duedate; } set { duedate = value; } }

        public bool IsCompleted { get { return iscompleted; } set { iscompleted = value; } }

        public taskitems( int id , string tit, string descrip, DateTime date)
        {
            taskid = id;
            title = tit;
            description = descrip;
            duedate = date;
            iscompleted = false;
        }






    }
}
