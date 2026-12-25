using Form.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Form.Application.Dto
{
    public class FormDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int RollNumber { get; set; }

        // DTO -> Entity (Database me save karne ke liye)
        public FormEntity ToEntity()
        {
            return new FormEntity
            {
                Id = (this.Id == null || this.Id == Guid.Empty) ? Guid.NewGuid() : this.Id.Value,
                Name = this.Name,
                Description = this.Description,
                RollNumber = this.RollNumber
            };
        }
        // Entity -> DTO (Database se Angular ko bhejne ke liye)
        public static FormDto FromEntity(FormEntity entity)
        {
            return new FormDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                RollNumber = entity.RollNumber
            };
        }
    }
}
