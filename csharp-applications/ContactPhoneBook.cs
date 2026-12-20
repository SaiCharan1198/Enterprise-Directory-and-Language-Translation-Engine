using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

public class PersonalContact
{
    [Required]
    public string GivenName { get; set; }

    [Required]
    public string MiddleInitial { get; set; }

    [Required]
    public string FamilyName { get; set; }

    public string Organization { get; set; }

    public string PreferredPronouns { get; set; }

    [Phone]
    [RegularExpression(@"^[1-9]\d{8}$", ErrorMessage = "Phone number must be a 9-digit number starting from 1-9.")]
    public string ContactNumber { get; set; }

    [EmailAddress]
    public string EmailID { get; set; }

    [DataType(DataType.Date)]
    public DateTime DOB { get; set; }

    public string LocationCode { get; set; }

    public override string ToString()
    {
        return $"{GivenName}, {MiddleInitial}, {FamilyName}, {Organization}, {PreferredPronouns}, {ContactNumber}, {EmailID}, {DOB.ToShortDateString()}, {LocationCode}";
    }
}

public class ContactBook
{
    private List<PersonalContact> contacts;

    public ContactBook()
    {
        contacts = new List<PersonalContact>();
    }

    public void AddNewContact(PersonalContact person)
    {
        contacts.Add(person);
    }

    public List<PersonalContact> RetrieveAllContacts()
    {
        return contacts;
    }

    // Method to search contacts by first name and last name
    public PersonalContact RetrieveContactByFullName(string firstName, string lastName)
    {
        return contacts.FirstOrDefault(c => string.Equals(c.GivenName, firstName, StringComparison.OrdinalIgnoreCase) &&
                                            string.Equals(c.FamilyName, lastName, StringComparison.OrdinalIgnoreCase));
    }

    public void UpdateContactByName(string firstName, string lastName, PersonalContact updatedPerson)
    {
        var contact = RetrieveContactByFullName(firstName, lastName);
        if (contact != null)
        {
            int index = contacts.IndexOf(contact);
            contacts[index] = updatedPerson;
        }
        else
        {
            throw new ArgumentException("Contact not found.");
        }
    }

    public void RemoveContactByName(string firstName, string lastName)
    {
        var contact = RetrieveContactByFullName(firstName, lastName);
        if (contact != null)
        {
            contacts.Remove(contact);
        }
        else
        {
            throw new ArgumentException("Contact not found.");
        }
    }

    public bool IsPhoneValid(string phoneNum)
    {
        return System.Text.RegularExpressions.Regex.IsMatch(phoneNum, @"^[1-9]\d{8}$");
    }
}

class ContactManagerApp
{
    static void Main(string[] args)
    {
        ContactBook registry = new ContactBook();
        int option;

        // Adding some predefined contacts
        registry.AddNewContact(new PersonalContact { GivenName = "Santhosh", MiddleInitial = "", FamilyName = "Konduri", Organization = "TechCorp", PreferredPronouns = "He/Him", ContactNumber = "809116627", EmailID = "Santosh@techcorp.com", DOB = new DateTime(1985, 6, 15), LocationCode = "NYC" });
        registry.AddNewContact(new PersonalContact { GivenName = "Dakshi", MiddleInitial = "", FamilyName = "Mupalla", Organization = "InnovateTech", PreferredPronouns = "She/Her", ContactNumber = "809123456", EmailID = "dakshi@innovatetech.com", DOB = new DateTime(1990, 3, 22), LocationCode = "LA" });
        registry.AddNewContact(new PersonalContact { GivenName = "Bhanu", MiddleInitial = "Teja", FamilyName = "Vala", Organization = "GlobalSystems", PreferredPronouns = "He/Him", ContactNumber = "809876543", EmailID = "Bhanu@globalsystems.com", DOB = new DateTime(1987, 11, 5), LocationCode = "Chicago" });
        registry.AddNewContact(new PersonalContact { GivenName = "Vaishnavi", MiddleInitial = "", FamilyName = "Kandikonda", Organization = "HealthCarePlus", PreferredPronouns = "She/Her", ContactNumber = "809112233", EmailID = "Vaishnavi.kandikonda@healthcareplus.com", DOB = new DateTime(1995, 8, 12), LocationCode = "India" });
        registry.AddNewContact(new PersonalContact { GivenName = "Sai Charan", MiddleInitial = "", FamilyName = "G", Organization = "EduSolutions", PreferredPronouns = "He/Him", ContactNumber = "809998877", EmailID = "Sai.Charan@edusolutions.com", DOB = new DateTime(1980, 12, 20), LocationCode = "Ireland" });

        do
        {
            // Main menu with validation
            string[] validMenuOptions = { "1", "2", "3", "4", "5", "0" };
            string menuOption;
            do
            {
                Console.WriteLine("\nMenu");
                Console.WriteLine("1: Add New Contact");
                Console.WriteLine("2: Show All Contacts");
                Console.WriteLine("3: Show Contact Details");
                Console.WriteLine("4: Update Contact");
                Console.WriteLine("5: Delete Contact");
                Console.WriteLine("0: Exit");
                Console.Write("Select an option: ");
                menuOption = Console.ReadLine();

                if (!validMenuOptions.Contains(menuOption))
                {
                    Console.WriteLine("Invalid option. Please select a valid option shown from the Menu.");
                }

            } while (!validMenuOptions.Contains(menuOption));

            option = Convert.ToInt32(menuOption);

            switch (option)
            {
                case 1:
                    // Add New Contact
                    Console.Write("Enter Given Name: ");
                    string givenName = Console.ReadLine();
                    Console.Write("Enter Middle Initial: ");
                    string middleInitial = Console.ReadLine();
                    Console.Write("Enter Family Name: ");
                    string familyName = Console.ReadLine();
                    Console.Write("Enter Organization: ");
                    string organization = Console.ReadLine();
                    Console.Write("Enter Pronouns: ");
                    string pronouns = Console.ReadLine();
                    Console.Write("Enter Contact Number (9-digit): ");
                    string contactNumber = Console.ReadLine();
                    Console.Write("Enter Email ID: ");
                    string emailID = Console.ReadLine();
                    Console.Write("Enter Date of Birth (YYYY-MM-DD): ");
                    DateTime.TryParse(Console.ReadLine(), out DateTime dob);
                    Console.Write("Enter Location Code: ");
                    string locationCode = Console.ReadLine();

                    if (registry.IsPhoneValid(contactNumber))
                    {
                        PersonalContact newContact = new PersonalContact
                        {
                            GivenName = givenName,
                            MiddleInitial = middleInitial,
                            FamilyName = familyName,
                            Organization = organization,
                            PreferredPronouns = pronouns,
                            ContactNumber = contactNumber,
                            EmailID = emailID,
                            DOB = dob,
                            LocationCode = locationCode
                        };
                        registry.AddNewContact(newContact);
                        Console.WriteLine("Contact successfully added into Contact Book.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid phone number. The contact will be added without a mobile number into Contact Book.");
                        PersonalContact newContactWithoutPhone = new PersonalContact
                        {
                            GivenName = givenName,
                            MiddleInitial = middleInitial,
                            FamilyName = familyName,
                            Organization = organization,
                            PreferredPronouns = pronouns,
                            ContactNumber = null,  // No phone number
                            EmailID = emailID,
                            DOB = dob,
                            LocationCode = locationCode
                        };
                        registry.AddNewContact(newContactWithoutPhone);
                        Console.WriteLine("Please update the contact with a valid number using Option 4 (Update Contact).");
                    }
                    break;

                case 2:
                    // Show All Contacts
                    Console.WriteLine("All Contacts:");
                    foreach (var contact in registry.RetrieveAllContacts())
                    {
                        Console.WriteLine(contact);
                    }
                    break;

                case 3:
                    // Show Contact Details by First and Last Name
                    Console.Write("Enter contact's first name to view: ");
                    string firstNameToView = Console.ReadLine();
                    Console.Write("Enter contact's last name to view: ");
                    string lastNameToView = Console.ReadLine();

                    // Retrieve the contact by full name
                    var contactDetails = registry.RetrieveContactByFullName(firstNameToView, lastNameToView);

                    if (contactDetails != null)
                    {
                        Console.WriteLine(contactDetails);
                    }
                    else
                    {
                        Console.WriteLine("Contact not found in the Contact Book.");
                    }
                    break;

                case 4:
                    // Modify Contact by Name
                    Console.Write("Enter contact's first name to update: ");
                    string nameToUpdateFirst = Console.ReadLine();
                    Console.Write("Enter contact's last name to update: ");
                    string nameToUpdateLast = Console.ReadLine();

                    var contactToUpdate = registry.RetrieveContactByFullName(nameToUpdateFirst, nameToUpdateLast);

                    if (contactToUpdate != null)
                    {
                        // Ask the user which fields to update
                        string[] validOptions = { "1", "2", "3", "4", "5", "6", "7", "8", "9" };
                        string userSelection;
                        do
                        {
                            Console.WriteLine("Which fields would you like to update? (You can select multiple options separated by commas):");
                            Console.WriteLine("1: Given Name");
                            Console.WriteLine("2: Middle Initial");
                            Console.WriteLine("3: Family Name");
                            Console.WriteLine("4: Organization");
                            Console.WriteLine("5: Pronouns");
                            Console.WriteLine("6: Contact Number");
                            Console.WriteLine("7: Email ID");
                            Console.WriteLine("8: Date of Birth");
                            Console.WriteLine("9: Location Code");
                            Console.Write("Enter your options: ");
                            userSelection = Console.ReadLine();

                            // Validate the selection
                            bool validSelection = userSelection.Split(',')
                                .All(option => validOptions.Contains(option.Trim()));

                            if (!validSelection || string.IsNullOrWhiteSpace(userSelection))
                            {
                                Console.WriteLine("Invalid selection. Please select correct options to update the fields in the Contact Book.");
                            }

                        } while (string.IsNullOrWhiteSpace(userSelection) || !userSelection.Split(',').All(option => validOptions.Contains(option.Trim())));

                        string[] optionsToUpdate = userSelection.Split(',');

                        foreach (var optionToUpdate in optionsToUpdate)
                        {
                            int fieldOption = int.Parse(optionToUpdate.Trim());
                            switch (fieldOption)
                            {
                                case 1:
                                    Console.Write("Enter New Given Name: ");
                                    contactToUpdate.GivenName = Console.ReadLine();
                                    break;
                                case 2:
                                    Console.Write("Enter New Middle Initial: ");
                                    contactToUpdate.MiddleInitial = Console.ReadLine();
                                    break;
                                case 3:
                                    Console.Write("Enter New Family Name: ");
                                    contactToUpdate.FamilyName = Console.ReadLine();
                                    break;
                                case 4:
                                    Console.Write("Enter New Organization: ");
                                    contactToUpdate.Organization = Console.ReadLine();
                                    break;
                                case 5:
                                    Console.Write("Enter New Pronouns: ");
                                    contactToUpdate.PreferredPronouns = Console.ReadLine();
                                    break;
                                case 6:
                                    Console.Write("Enter New Contact Number (9-digit): ");
                                    string newContactNumber = Console.ReadLine();
                                    if (registry.IsPhoneValid(newContactNumber))
                                    {
                                        contactToUpdate.ContactNumber = newContactNumber;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid phone number. No changes made.");
                                    }
                                    break;
                                case 7:
                                    Console.Write("Enter New Email ID: ");
                                    contactToUpdate.EmailID = Console.ReadLine();
                                    break;
                                case 8:
                                    Console.Write("Enter New Date of Birth (YYYY-MM-DD): ");
                                    DateTime.TryParse(Console.ReadLine(), out DateTime newDOB);
                                    contactToUpdate.DOB = newDOB;
                                    break;
                                case 9:
                                    Console.Write("Enter New Location Code: ");
                                    contactToUpdate.LocationCode = Console.ReadLine();
                                    break;
                                default:
                                    Console.WriteLine("Invalid option. No changes made.");
                                    break;
                            }
                        }

                        registry.UpdateContactByName(nameToUpdateFirst, nameToUpdateLast, contactToUpdate);
                        Console.WriteLine("Contact updated successfully in the Contact Book.");
                    }
                    else
                    {
                        Console.WriteLine("Contact not found in the Contact Book.");
                    }
                    break;

                case 5:
                    // Delete Contact by Name
                    Console.Write("Enter contact's first name to delete: ");
                    string nameToDeleteFirst = Console.ReadLine();
                    Console.Write("Enter contact's last name to delete: ");
                    string nameToDeleteLast = Console.ReadLine();

                    try
                    {
                        registry.RemoveContactByName(nameToDeleteFirst, nameToDeleteLast);
                        Console.WriteLine("Contact deleted successfully from the Contact Book.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 0:
                    Console.WriteLine("Exiting the Contact Book...");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again by Choosing the Option shown in Menu.");
                    break;
            }

        } while (option != 0);
    }
}