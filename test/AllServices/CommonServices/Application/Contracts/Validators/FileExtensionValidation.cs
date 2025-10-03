using System.ComponentModel.DataAnnotations;

namespace test.AllServices.CommonServices.Application.Contracts.Validators
{
    public class FileExtensionValidation : ValidationAttribute
    {
        public string enErrorMessage;
        public string faErrorMessage;
        public string lang = "fa-IR";
        public FileExtentions.FileType[]  types;

        //public FileExtensionValidation(string enErrorMessage, string faErrorMessage, List<FileExtentions.FileType> types)
        //{
        //    this.enErrorMessage = enErrorMessage;
        //    this.faErrorMessage = faErrorMessage;
        //    this.types = types;
        //}

        protected override ValidationResult IsValid(
        object value, ValidationContext validationContext)
        {

            if (value is List<IFormFile>)
            {
                var files = value as List<IFormFile>;
                if (files[0] != null)
                {
                    using (var memory = new MemoryStream())
                    {
                        foreach (var file in files)
                        {
                            var FileExtension = Path.GetExtension(file.FileName);
                            file.CopyTo(memory);
                            bool result = false;
                            foreach (var type in types)
                            {
                                result = FileExtentions.IsValidFile(memory.ToArray(), type, FileExtension.Replace('.', ' '));
                                if (result == true)
                                    break;
                            }
                            if (!result)
                            {
                                return new ValidationResult(GetErrorMessage());
                            }
                        }
                    }
                }
            }
            else
            {
                var file = value as IFormFile;
                if (file != null)
                {
                    using (var memory = new MemoryStream())
                    {
                        var FileExtension = Path.GetExtension(file.FileName);
                        file.CopyTo(memory);
                        bool result = false;
                        foreach (var type in types)
                        {
                            result = FileExtentions.IsValidFile(memory.ToArray(), type, FileExtension.Replace('.', ' '));
                            if (result == true)
                                break;
                        }
                        if (!result)
                        {
                            return new ValidationResult(GetErrorMessage());
                        }
                    }
                }
            }

            return ValidationResult.Success;
        }

        public string GetErrorMessage()
        {
            if (lang == "en")
            {
                return enErrorMessage;
            }
            return faErrorMessage;
        }
    }
}
