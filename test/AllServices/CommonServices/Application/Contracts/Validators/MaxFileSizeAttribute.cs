using System.ComponentModel.DataAnnotations;

namespace test.AllServices.CommonServices.Application.Contracts.Validators
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        public int maxFileSize;
        public string enErrorMessage;
        public string faErrorMessage;
        public string lang = "fa-IR";

        //public MaxFileSizeAttribute(string enErrorMessage , string faErrorMessage)
        //{
        //    this.enErrorMessage = enErrorMessage;
        //    this.faErrorMessage = faErrorMessage;
        //}

        protected override ValidationResult IsValid(
        object value, ValidationContext validationContext)
        {
            if (value is List<IFormFile>)
            {
                var files = value as List<IFormFile>;
                if (files[0] != null)
                {
                    foreach (var file in files)
                    {
                        if (file.Length > maxFileSize)
                        {
                            return new ValidationResult(GetErrorMessage());
                        }
                    }

                }
            }
            else
            {
                var file = value as IFormFile;
                if (file != null)
                {
                    if (file.Length > maxFileSize)
                    {
                        return new ValidationResult(GetErrorMessage());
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
