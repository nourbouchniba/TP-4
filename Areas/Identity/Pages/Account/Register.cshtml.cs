
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP2.Models;
using TP2.Services;

namespace TP2.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly CustomerService _customerService;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            CustomerService customerService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _customerService = customerService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = "";

            [Required]
            [StringLength(100, MinimumLength = 1)]
            public string City { get; set; } = "";

            [Required]
            [StringLength(100, MinimumLength = 8)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = "";

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password")]
            public string ConfirmPassword { get; set; } = "";
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return Page();

            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                City = Input.City
            };

            var result = await _userManager.CreateAsync(
                user, Input.Password);

            if (result.Succeeded)
            {
                Customer? customer = null;

                try
                {
                    var roleResult = await _userManager.AddToRoleAsync(
                        user, "Customer");

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Impossible d'attribuer le rôle Customer.");
                    }

                    customer = await _customerService
                        .CreateCustomerAsync(Input.Email);

                    user.CustomerId = customer.Id;

                    var updateResult = await _userManager.UpdateAsync(user);

                    if (!updateResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Impossible de lier le compte au client.");
                    }
                }
                catch
                {
                    if (customer != null)
                    {
                        await _customerService.DeleteCustomerAsync(customer);
                    }

                    await _userManager.DeleteAsync(user);

                    ModelState.AddModelError(
                        "", "Erreur lors de la création du compte.");

                    return Page();
                }

                await _signInManager.SignInAsync(
                    user, isPersistent: false);

                if (!string.IsNullOrEmpty(returnUrl)
                    && returnUrl != "/"
                    && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToAction("Index", "Movie");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty, error.Description);
            }

            return Page();
        }
    }
}
