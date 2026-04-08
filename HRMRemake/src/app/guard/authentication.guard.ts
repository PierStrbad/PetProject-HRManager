import { Router } from '@angular/router';
import { Injectable } from '@angular/core';
import { AccountService } from '../services/account/account.service';
import { NoitificationService } from '../services/notification/noitification.service';

@Injectable({providedIn: 'root'})
export class PermissionService
{
  constructor(private accountServ: AccountService, private router: Router, private notifiServ: NoitificationService) {}

  async canActivate(): Promise<boolean>
  {
    if (await this.accountServ.isLoggedIn()) { 
      return true;
    }
    this.notifiServ.openSnackbar("Permission denied");
    this.router.navigate(['']);
    return false;
  }
}