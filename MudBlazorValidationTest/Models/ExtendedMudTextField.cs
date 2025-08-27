namespace MudBlazorValidationTest.Models
{
    using MudBlazor;

    public class ExtendedMudTextField<T> : MudTextField<T>
    {
        public virtual async Task ResetTouched()
        {
            await InputReference.ResetAsync();
            await ResetAsync();
            //await ResetValueAsync3();
            //ResetValidation();
           // await Clear();
        }

        private async Task ResetValueAsync2()
        {
            await WriteValueAsync(default);
            Touched = false;
            StateHasChanged();
        }

        private async Task ResetValueAsync3()
        {
            await SetTextAsync(null, updateValue: true);
            await base.ResetValueAsync();
        }
    }
}
