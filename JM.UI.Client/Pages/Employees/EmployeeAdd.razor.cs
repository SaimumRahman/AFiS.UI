// CompanyListComponent.razor.cs
using JM.UI.Entities.Model.Bank;
using JM.UI.Entities.Model.Company;
using JM.UI.Entities.Model.Designations;
using JM.UI.Entities.Model.Employees;
using JM.UI.Entities.Model.Shift;
using JM.UI.Entities.Model.Stores;
using JM.UI.Entities.Model.Users;
using JM.UI.Service.UnitOfWork;
using JM.UI.Service.Users;
using JM.UIWeb.CustomBase;
using Microsoft.AspNetCore.Components;
using Radzen;
using Radzen.Blazor;
using RadzenBlazorDemos.Server.Models.Northwind;

namespace JM.UI.Client.Pages.Employees
{
    public partial class EmployeeAddComponent : AddEditPageBase
    {
        [Inject] public IServiceUnitOfWork _serviceUnitOfWork { get; set; } = default!;
        [Inject] public IUserAuthService _userAuthService { get; set; } = default!;

        [Parameter] public int? Id { get; set; }

        protected EmployeeModelDTO Employee { get; set; } = new();
        protected bool IsProcessing { get; set; } = false;
        protected bool IsLoading { get; set; } = false;
        protected bool IsEditMode => Id.HasValue && Id.Value > 0;
        protected string PageTitle => IsEditMode ? "Edit Employee" : "Add New Employee";
        protected string PageIcon => IsEditMode ? "edit" : "person_add";

        // Dropdown Lists
        protected List<BanksDTO> Banks { get; set; } = new();
        protected List<StoreDTO> Stores { get; set; } = new();
        protected bool CanSelectAnyStore { get; set; }
        protected List<DesignationDTO> Designations { get; set; } = new();
       protected List<ShiftDTO> Shifts { get; set; } = new();

        // Gender Options
        protected List<string> GenderOptions { get; set; } = new() { "Male", "Female", "Other" };

        // Blood Group Options
        protected List<string> BloodGroupOptions { get; set; } = new() { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };

        // Marital Status Options
        protected List<string> MaritalStatusOptions { get; set; } = new() { "Single", "Married", "Divorced", "Widowed" };

        // Religion Options
        protected List<string> ReligionOptions { get; set; } = new() { "Islam", "Hinduism", "Buddhism", "Christianity", "Other" };

        // Status Options
        protected List<StatusOption> StatusOptions { get; set; } = new()
        {
            new StatusOption { Value = 1, Text = "Active" },
            new StatusOption { Value = 0, Text = "Inactive" },
            new StatusOption { Value = 2, Text = "On Leave" },
            new StatusOption { Value = 3, Text = "Terminated" }
        };

        protected override async Task OnInitializedAsync()
        {
            NavigationGuard.IsGuardActive = true;
            await TokenService.InitializeTokenAsync();
            await LoadDropdowns();

            if (IsEditMode)
            {
                await LoadEmployee();
            }
            else
            {
                await InitializeEmployee();
                StateHasChanged();
            }
        }

        private async Task LoadDropdowns()
        {
            try
            {
                // Load Banks
                Banks = (await _serviceUnitOfWork.BanksService.GetBankss()).ToList();

                // Load Stores
                var access = await ResolveStoreAccessAsync();
            CanSelectAnyStore = access.CanSelectAnyStore;
            Stores = access.AccessibleStores.ToList();
            if (!CanSelectAnyStore && access.UserStoreId > 0 && Employee.StoreId <= 0)
                Employee.StoreId = access.UserStoreId;

                // Load Designations
                Designations = (await _serviceUnitOfWork.DesignationService.GetDesignations()).ToList();

                // Load Shifts
                Shifts = (await _serviceUnitOfWork.ShiftService.GetShift()).ToList();
            }
            catch (Exception ex)
            {
                notificationService.Notify(
                    NotificationSeverity.Error,
                    "Error",
                    $"Failed to load dropdown data: {ex.Message}"
                );
            }
        }


        private async Task LoadEmployee()
        {
            try
            {
                IsLoading = true;
                var employee = await _serviceUnitOfWork.EmployeeService.GetEmployeeById(Id!.Value);

                if (employee == null)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error", "Employee not found.");
                    NavigationManager.NavigateTo("/EmployeeList");
                    return;
                }

                Employee = employee;
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error", $"Failed to load employee: {ex.Message}");
                NavigationManager.NavigateTo("/EmployeeList");
            }
            finally
            {
                IsLoading = false;
            }
        }
        protected async Task CheckSurname()
        {
            if (Employee.Surname.ToCharArray().Length > 4)
            {
                var existingEmployee = await _serviceUnitOfWork.EmployeeService.GetEmployeeBySurname(Employee.Surname);
                if (existingEmployee != null && existingEmployee.Id != Employee.Id)
                {
                    notificationService.Notify(NotificationSeverity.Warning, "Warning", "An employee with this surname already exists.");
                }
            }
            else
            {
                notificationService.Notify(NotificationSeverity.Warning, "Warning", "Surname must grater than 4 Characters");
            }
        }
        private async Task InitializeEmployee()
        {
            Employee = await _serviceUnitOfWork.EmployeeService.CreateNewEmployee();
        }

        protected async Task Save()
        {
            var userObj = await sessionStorage.GetAsync<string>("UserId");
            int userId = 0;

            if (!string.IsNullOrEmpty(userObj.Value))
            {
                int.TryParse(userObj.Value, out userId);
            }

            if (IsEditMode)
            {
                Employee.ModifiedBy = userId.ToString();
            }
            else
            {
                Employee.CreatedBy = userId.ToString();
            }

            var validation = await _serviceUnitOfWork.EmployeeService.ValidateEmployee(Employee);
            if (!validation.IsValid)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Validation", validation.ErrorMessage);
                return;
            }

            try
            {
                IsProcessing = true;
                var result = await _serviceUnitOfWork.EmployeeService.SaveUpdateEmployee(Employee);


                if (Employee.IsUserCreate && result.IsSuccessStatus == true)
                {
                    if (Employee.IsUserCreated)
                    {
                        // A login user already exists for this employee — update its
                        // password when a new one has been provided (edit mode).
                        if (!string.IsNullOrWhiteSpace(Employee.Password))
                        {
                            await _userAuthService.ResetUserPassword(Employee.Surname, Employee.Password);
                        }
                    }
                    else
                    {
                        RegisterRequest loginRequest = new RegisterRequest
                        {
                            Email = Employee.Email,
                            Username = Employee.Surname,
                            Password = Employee.Password,
                            PhoneNumber = Employee.Contact,
                            ConfirmPassword = Employee.ConfirmPassword,
                        };
                        await _userAuthService.Register(loginRequest);
                    }
                }

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Success",
                        IsEditMode ? "Employee updated successfully!" : "Employee created successfully!");
                    NavigationManager.NavigateTo("/EmployeeList");
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error", result.Message);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error", $"Failed to save employee: {ex.Message}");
            }
            finally
            {
                IsProcessing = false;
            }
        }

        protected async Task SaveAndNew()
        {
            if (IsEditMode)
            {
                await Save();
                return;
            }

            var userObj = await sessionStorage.GetAsync<string>("UserId");
            int userId = 0;

            if (!string.IsNullOrEmpty(userObj.Value))
            {
                int.TryParse(userObj.Value, out userId);
            }

            Employee.CreatedBy = userId.ToString();

            var validation = await _serviceUnitOfWork.EmployeeService.ValidateEmployee(Employee);
            if (!validation.IsValid)
            {
                notificationService.Notify(NotificationSeverity.Warning, "Validation", validation.ErrorMessage);
                return;
            }

            try
            {
                IsProcessing = true;
                var result = await _serviceUnitOfWork.EmployeeService.SaveUpdateEmployee(Employee);

                if (result.IsSuccessStatus)
                {
                    notificationService.Notify(NotificationSeverity.Success, "Success", "Employee created successfully!");
                    await InitializeEmployee();
                    StateHasChanged();
                }
                else
                {
                    notificationService.Notify(NotificationSeverity.Error, "Error", result.Message);
                }
            }
            catch (Exception ex)
            {
                notificationService.Notify(NotificationSeverity.Error, "Error", $"Failed to save employee: {ex.Message}");
            }
            finally
            {
                IsProcessing = false;
            }
        }
        protected void OnIsUserCreateChanged(bool value)
        {
            Employee.IsUserCreate = value;

            if (!value)
            {
                Employee.Surname = string.Empty;
                Employee.Password = string.Empty;
                Employee.ConfirmPassword = string.Empty;
            }
        }
        protected void Cancel()
        {
            NavigationManager.NavigateTo("/EmployeeList");
        }

        protected async Task Reset()
        {
            if (IsEditMode)
            {
                await LoadEmployee();
            }
            else
            {
                await InitializeEmployee();
            }
            StateHasChanged();
        }

        protected void CopyPresentToPermanent()
        {
            Employee.PermanentAddress = Employee.PresentAddress;
            StateHasChanged();
        }
        public void Dispose()
        {
            // Deactivate when leaving the page
            NavigationGuard.IsGuardActive = false;
        }
    }

    public class StatusOption
    {
        public int Value { get; set; }
        public string Text { get; set; } = string.Empty;
    }

}