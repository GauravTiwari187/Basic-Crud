using Form.Application.Dto;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Form.Application.Interface;

namespace Form.Application.Interface
{
    public interface IFormService
    {        
            Task<List<FormDto>> GetAllAsync();
            Task<FormDto?> GetByIdAsync(Guid id);
            Task<FormDto> CreateAsync(FormDto dto);
            Task<FormDto?> UpdateAsync(Guid id, FormDto dto);
            Task<bool> DeleteAsync(Guid id);    
    }
}
