using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace todolibrary
{
    internal class taskmanager
    {
        private List<taskitems> tasks = new List<taskitems>();
        private int nextid = 1;

        public void addtask(string tit, string desc, DateTime date)
        {
            taskitems t = new taskitems(nextid, tit, desc, date);
            tasks.Add(t);
            nextid++;
        }

        public void update(int id, string tit, string desc, DateTime date)
        {
            foreach (var t in tasks)
            {
                if (t.Id==id)
                {
                    t.Title = tit;
                    t.Description = desc;
                    t.DueDate = date;

                }
            }
        }

        public void delete(int id)
        {
            tasks.RemoveAll(t => t.Id==id);
        }

        public List<taskitems> getalltasks()
        {
            return tasks;
        }

        public void markascompleted(int id)
        {
            foreach (var t in tasks)
            {
                if (t.Id==id)
                {
                    t.IsCompleted = true;
                }
            }
        }
    }
}
