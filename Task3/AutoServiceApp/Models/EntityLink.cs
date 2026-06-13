using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServiceApp.Models
{
    public class EntityLink<T> where T : BaseEntity
    {
        public string Id { get; set; } = "";

        [System.Text.Json.Serialization.JsonIgnore]
        public T? Entity { get; set; }

        public EntityLink() { }
        public EntityLink(string id) => Id = id;
        public EntityLink(T entity)
        {
            Entity = entity;
            Id = entity.Id;
        }
    }
}
