import { Component, OnInit, signal } from '@angular/core';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators, FormControl } from '@angular/forms';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { RouterModule } from '@angular/router';
import { NoitificationService } from '../../services/notification/noitification.service';
import { AccountService } from '../../services/account/account.service';
import { AccountResetPasswordModel } from '../../models/accountModel';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule, MatFormFieldModule, MatButtonModule, MatIconModule, MatInput, RouterModule],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css'
})
export class ForgotPasswordComponent implements OnInit {
  emailFormControl : FormControl = new FormControl('', [Validators.required, Validators.email]);
  resetF!: FormGroup;
  hidePassword = signal(true);
  hideConfirmPassword = signal(true);

  constructor(private fb: FormBuilder, private notifiServ: NoitificationService, private accountServ: AccountService) {}

  ngOnInit(): void {
    this.resetF = this.fb.nonNullable.group({
      ResetCode: ['', [Validators.required, Validators.pattern('^[0-9A-Z]+$')]],
      NewPassword: ['', [Validators.required]],
      ConfirmPassword: ['', [Validators.required]]
    });
  }

  clickEventPassword(event: MouseEvent) {
    this.hidePassword.set(!this.hidePassword());
    event.stopPropagation();
  }

  clickEventConfirmPassword(event: MouseEvent) {
    this.hideConfirmPassword.set(!this.hideConfirmPassword());
    event.stopPropagation();
  }

  resetPassword(): void {
    if (this.resetF.valid) {
      if (this.resetF.value.NewPassword === this.resetF.value.ConfirmPassword) {
        const payload: AccountResetPasswordModel = {
          NewPassword: this.resetF.value.NewPassword,
          AccountCode: this.resetF.value.ResetCode
        }
        
        this.accountServ.resetAccountPassword(payload).subscribe(() => {
            this.notifiServ.openSnackbar("Password was successfully reset!");
            this.resetF.reset();
        });
      }
      else {
        this.resetF.controls['NewPassword'].markAsTouched();
        this.resetF.controls['ConfirmPassword'].markAsTouched();
        this.notifiServ.openSnackbar("Password ≠ Confirm Password");
      }
    }
    else {
      this.notifiServ.openSnackbar("Please fill in the form");
      this.resetF.markAllAsTouched();
    }
  }

  requestResetCode(): void {
    if (this.emailFormControl.valid) {
      this.accountServ.requestResetCode(this.emailFormControl.value).subscribe(() => {
          this.notifiServ.openSnackbar("Reset code sent, check your inbox");
          this.emailFormControl.reset();
      });
    }
    else {
      this.notifiServ.openSnackbar("Enter a valid email address");
      this.emailFormControl.markAllAsTouched();
    }
  }
}
