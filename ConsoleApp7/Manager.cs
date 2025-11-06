using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    public class Manager<T> where T : BaseEntity
    {
        public List<T> entities = new List<T>();
        public void Add(T entity)
        {
            bool isExist = false;
            for(int i = 0; i < entities.Count; i++){
                if (entity.Id == entities[i].Id)
                {
                    isExist = true;
                }
            }
            if (!isExist)
            {
                entities.Add(entity);
                Console.WriteLine("New object added!");
            }
            else Console.WriteLine("Object is already in list!");
        }
        public void Remove(int Id)
        {
            int index = -1;
            for(int i=0; i < entities.Count; i++)
            {
                if (Id == entities[i].Id)
                {
                    index = Id;
                    entities.RemoveAt(Id);
                    
                }
                
            }
            if (index == -1)
            {
                Console.WriteLine("There is no object in this Id!");
            }
        }
        public void Update(T entity)
        {
            Console.WriteLine("Id daxil et");
            int id= Convert.ToInt32(Console.ReadLine());
            bool isExist = false;
            for (int i=0; i<entities.Count; i++)
            {
                
                if (id == entities[i].Id)
                {
                    isExist = true;
                    entities[i]= entity;

                }
            }
            if (!isExist)
            {
                Console.WriteLine("Duzgun id daxil edin!");
            }
            
        }
        public List<T> GetAll()
        {
            return entities;
        }
        public void GetById(int Id)
        {
            for(int i=0; i<entities.Count; i++)
            {
                if (Id == entities[i].Id)
                {
                    Console.WriteLine(entities[i].Id);
                }
                else Console.WriteLine("Duzgun id daxil edin!");
            }
        }
    }
}
