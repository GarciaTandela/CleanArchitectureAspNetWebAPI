using CleanArchitecture.Domain.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public sealed class Member: Entity
    {
        public string? FirstName { get; private set; }
        public string? LastName { get; private set; }
        public string? Email { get; private set; }
        public string? Gender { get; private set; }
        public bool? IsActive { get; private set; }

        public Member()
        {
            
        }

        public Member(string? firstName, string? lastName, string? email, string ? gender, bool ? isActive)
        {
            ValidateDomain(firstName, lastName, email, gender, isActive);
        }

        [JsonConstructor]
        public Member(int id, string? firstName, string? lastName, string? email, string? gender, bool? isActive)
        {
            DomainValidation.When(id < 0, "Invalid member id");
            Id = id;
            ValidateDomain(firstName, lastName, email, gender, isActive);
        }

        public void Update(string? firstName, string? lastName, string? email, string? gender, bool? isActive)
        {
            ValidateDomain(firstName, lastName, email, gender, isActive);
        }

        private void ValidateDomain(string? firstName, string? lastName, string? email, string? gender, bool? isActive)
        {
            DomainValidation.When(string.IsNullOrEmpty(firstName), "First name is required");
            DomainValidation.When(firstName?.Length < 3, "First name too short, minimum 3 characters");
            DomainValidation.When(string.IsNullOrEmpty(lastName), "Last name is required");
            DomainValidation.When(lastName?.Length < 3, "First name too short, minimum 3 characters");
            DomainValidation.When(email?.Length > 250, "Invalid email, too long, maximum 250 characters");
            DomainValidation.When(email?.Length < 6, "Invalid email, too short, minimum 6 characters");
            DomainValidation.When(string.IsNullOrEmpty(gender), "Gender is required");
            DomainValidation.When(!isActive.HasValue, "Must define activity");

            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Gender = gender;
            IsActive = isActive;
        }
    }
}
