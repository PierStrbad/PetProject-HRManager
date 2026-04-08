import { ChangeDetectionStrategy, Component, HostListener, OnInit, inject, signal } from '@angular/core';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { Router, RouterModule } from '@angular/router';
import { AccountService } from '../../services/account/account.service';
import { AccoutLoginModel } from '../../models/accountModel';
import { HttpClientModule } from '@angular/common/http';
import { NoitificationService } from '../../services/notification/noitification.service';
import { MatDialog } from '@angular/material/dialog';
import { DialogCardComponent } from '../dialog-card/dialog-card.component';
import { LocalStorageService } from '../../services/storageServices/local/local-storage.service';


@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInput, MatButtonModule, MatIconModule, RouterModule, HttpClientModule,],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent implements OnInit {

  accountServ = inject(AccountService);
  readonly dialog = inject(MatDialog);
  readonly localStorageServ = inject(LocalStorageService);
  readonly notifiServ = inject(NoitificationService);

  loginF!: FormGroup;
  hide = signal(true);

  constructor(private fb: FormBuilder, private route: Router) {}

  ngOnInit(): void {
    this.loginF = this.fb.nonNullable.group({
      AccountName: ['', [Validators.required]],
      Password: ['', [Validators.required]]
    });
  }

  @HostListener('document:keydown', ['$event'])
  handleKeyDown(event: KeyboardEvent) {
    if (event.key === "Enter")
      this.validateLogin();
  }

  clickEvent(event: MouseEvent) {
    this.hide.set(!this.hide());
    event.stopPropagation();
  }
  
  async validateLogin() {
    if (this.loginF.valid) 
    {
      const accountData: AccoutLoginModel = {
        AccountName: this.loginF.get('AccountName')?.value,
        Password: this.loginF.get('Password')?.value
      };
      
      const obj: any = await this.accountServ.login(accountData);

      if (obj) {
        this.localStorageServ.setItem('token', obj.TokenData.Token);
        this.localStorageServ.setItem('refreshToken', obj.TokenData.RefreshToken);

        if(!await this.accountServ.loadAuthStatus()) {
          this.notifiServ.openSnackbar("Unable to permit you access to the site");
          this.accountServ.logout();
          return;
        }

        if (obj.FirstTimeLogin) {
          this.openDialog('0ms', '0ms');
          this.route.navigateByUrl('/home-page/account-settings');
        }
        else {
          this.route.navigateByUrl('/home-page/candidate');
        }
        this.notifiServ.openSnackbar("Login Success");
      }
    } 
    else if (this.loginF.get('AccountName')?.value == "" && this.loginF.get('Password')?.value == "") {
      this.notifiServ.openSnackbar("Please fill in the form.");
    }
    else {
      this.notifiServ.openSnackbar("Invalid form!");
    }
  }

  openDialog(enterAnimationDuration: string, exitAnimationDuration: string): void {
    this.dialog.open(DialogCardComponent, {
      width: '300px',
      enterAnimationDuration,
      exitAnimationDuration,
    });
  }
}
