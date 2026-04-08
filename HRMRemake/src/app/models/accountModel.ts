export interface AccountModel 
{
    Id: string,
    Role: string,
    FirstName: string,
    LastName: string,
    AccountName: string,
    AccountEmail: string,
    AccountStatus: string,
    AccountHasPermission: boolean
}

export interface AccoutLoginModel
{
    AccountName: string,
    Password: string
}

export interface AccountShowModel 
{
    FirstName: string,
    LastName: string,
    AccountName: string,
    AccountEmail: string
}

export interface AccountCreateModel 
{
    FirstName: string,
    LastName: string,
    AccountName: string,
    AccountEmail: string,
    Password: string
}

export interface AccountResetPasswordModel 
{
    NewPassword: string,
    AccountCode: string
}