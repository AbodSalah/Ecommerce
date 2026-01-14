# Kiosk App

## Environment Setup Guide

### Prerequisites
- .NET 7 or higher
- MySQL 8 or newer
- Recommended IDE: Visual Studio

## Git Guidelines

Here's how to work with Git in this repository:

1. Start by creating a new branch from `main`.
2. Make your changes on this branch.
3. Commit your changes and push them.
4. Open a Pull Request to `main` and add `iih-admin` as a reviewer along with other relevant colleagues (if any).
5. Notify your colleagues with changes and wait for their code reviews (if any).
6. Merge to `main` when code review threads are resolved.

### Branch Names
Use these naming conventions for your branches:

#### For new features/functionalities:
Use action-packed verbs like: (add, change, delete)
feature/epic-name/<ticket-id>-add-feature-name Example: 💥 feature/catalog/112-add-product-add-ons

#### For enhancements on existing features/functionalities:
Use power verbs like: (support, enhance, modify)
enhancement/epic-name/<ticket-id>-support-enhancement-name Example: 🛠️ enhancement/catalog/113-support-add-ons-dependency

#### For fixing bugs:
Use heroic verbs like: (fix, handle)
bugfix/epic-name/<ticket-id>-fix-bug-name Example: 🐛 bugfix/catalog/114-fix-delete-add-on-error

### Commit Messages
Use Conventional Commits with this format:
<type>[optional scope]: <description>[optional body][optional footer(s)]
Allowed types:
- `feat`: for adding or deleting new features.
- `fix`: for fixing a bug.
- `refactor`: for refactoring or restructuring the code. 🔄

For more details and examples, check out [Conventional Commits](https://www.conventionalcommits.org).

## How To Set Up

### MySQL Download
This is a download link: [MySQL Installer](https://dev.mysql.com/downloads/installer/)

### MySQL Installation Steps and Selected Options:

1. **Type and Networking**
   - Config Type: Select "Development Computer"
   - Connectivity: Check "TCP/IP" and ensure the Port is "3306"
   - Check "Open Windows Firewall ports for network access"
   - Advanced Configuration: Check "Show Advanced and Logging Options"
   - Click "Next"

2. **Authentication Method**
   - Choose "Use Strong Password Encryption for Authentication (RECOMMENDED)"
   - Click "Next"

3. **Accounts and Roles**
   - Enter and confirm the password for the root account
   - Click "Next"

4. **Windows Service**
   - Windows Service Name: Use the default, "MySQL80"
   - Check "Start the MySQL Server at System Startup"
   - Run Windows Service as...: Choose "Standard System Account"
   - Click "Next"

5. **Logging Options**
   - Error Log: Enter a custom name if desired, or leave the default
   - Optionally, check "General Log" and/or "Slow Query Log" and provide file paths if logging is desired
   - Optionally, check "Binary Log" and provide a file path for binary logging
   - Click "Next"

6. **Advanced Options**
   - Server ID: Ensure it is set to a unique numeric identifier, e.g., "2"
   - Table Names Case: Choose "Preserve Given Case"
   - This option sets the lower_case_table_names system variable to "2" for case-sensitive table names.
   - Click "Next"
