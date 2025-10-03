using test.AllServices.CommonServices.Domain.Config;
using System.ComponentModel.DataAnnotations;

namespace test.AllServices.CommonServices.Application.Contracts.Validators
{
    public class MyRequired : RequiredAttribute
    {
        public string propName { get; set; }
        public string EnglishpropName { get; set; }

        public MyRequired(string propName, string EnglishpropName = "")
        {
            this.propName = propName;
            this.EnglishpropName = EnglishpropName;
        }
        protected override ValidationResult IsValid(
        object value, ValidationContext validationContext)
        {
            string cultureName = Language.fa_IR;
            if (Language.IsMultiLangActive)
            {
                var _httpContextAccessor = (IHttpContextAccessor)validationContext.GetRequiredService(typeof(IHttpContextAccessor));
               // cultureName = _httpContextAccessor.HttpContext.Features.Get<IRequestCultureFeature>().RequestCulture.Culture.Name;
            }
            ErrorMessage = Message.GetMyRequiredMessage(propName, EnglishpropName, cultureName);
            if (value is null)
            {
                return new ValidationResult(ErrorMessage);
            }
            if (value.GetType() == typeof(string))
            {
                string s = (string)value;
                if (string.IsNullOrWhiteSpace(s))
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            if (value.GetType() == typeof(List<Type>))
            {
                var temp = (List<Type>)value;

                if (temp.Count == 0)
                {
                    return new ValidationResult(ErrorMessage);
                }
                return ValidationResult.Success;
            }
            if (value is byte|| value is short|| value is int || value is long)
            {
                if (Convert.ToInt64(value) <= 0)
                {
                    return new ValidationResult(ErrorMessage);
                }
                return ValidationResult.Success;
            }
            if (value is DateTime)
            {
                //if (Convert.ToDateTime(value) == DateTime.MinValue)
                //{
                //    return new ValidationResult(ErrorMessage);
                //}
                var thisYear = DateTime.Now.Year;
                if (Convert.ToDateTime(value).Year < thisYear - 127)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            var result = base.IsValid(value);
            if (!result)
            {
                return new ValidationResult(ErrorMessage);
            }
            else
            {
                return ValidationResult.Success;
            }
        }

    }
}
