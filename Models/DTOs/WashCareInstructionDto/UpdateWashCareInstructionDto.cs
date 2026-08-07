namespace Qlabs.Models.DTOs.WashCareInstructionDto
{
    public class UpdateWashCareInstructionDto
    {
        private string _washCareInstructionName = string.Empty;

        public string WashCareInstructionName 
        { 
            get => _washCareInstructionName; 
            set => _washCareInstructionName = value; 
        }

        public string Instruction 
        { 
            get => _washCareInstructionName; 
            set 
            { 
                if (!string.IsNullOrWhiteSpace(value) && string.IsNullOrWhiteSpace(_washCareInstructionName))
                {
                    _washCareInstructionName = value;
                }
            } 
        }

        public int GroupId { get; set; }
    }
}
