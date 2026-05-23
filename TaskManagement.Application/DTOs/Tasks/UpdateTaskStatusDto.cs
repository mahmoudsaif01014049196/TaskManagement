using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.DTOs.Tasks
{
    public class UpdateTaskStatusDto
    {
        public Guid taskId { get; set; }
        public TaskStatus Status { get; set; }
    }
}
