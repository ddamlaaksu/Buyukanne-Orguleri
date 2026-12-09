using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BuyukanneOrguleri.Web.ModelBinders
{
    //Türkiye fiyat için
    public class TurkishDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(
            ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider
                .GetValue(bindingContext.ModelName);

            if (valueResult == ValueProviderResult.None)
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    "Lütfen ürün fiyatını giriniz.");

                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(
                bindingContext.ModelName, valueResult);

            var value = valueResult.FirstValue?.Trim();

            var culture = new CultureInfo("tr-TR");

            if (!string.IsNullOrEmpty(value) &&
                Regex.IsMatch(value, @"^[0-9]+(,[0-9]{1,2})?$") &&
                decimal.TryParse(
                    value,
                    NumberStyles.AllowDecimalPoint,
                    culture,
                    out decimal price))
            {
                bindingContext.Result =
                    ModelBindingResult.Success(price);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    "Geçerli bir fiyat giriniz. Örnek: 950,50");
            }

            return Task.CompletedTask;
        }
    }
}