import { Component, computed, inject, OnInit, Signal } from '@angular/core';
import { AccountModel, AccountShowModel } from '../../../models/accountModel';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { RouterModule } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { AccountService } from '../../../services/account/account.service';
import { NoitificationService } from '../../../services/notification/noitification.service';
import { SessionStorage } from '../../../services/storageServices/session/session-storage.service';
import { LocalStorageService } from '../../../services/storageServices/local/local-storage.service';

@Component({
  selector: 'app-account-settings',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInput, 
    MatButtonModule, MatIconModule, RouterModule, MatDatepickerModule, MatSelectModule,
    CommonModule, MatSlideToggleModule],
  templateUrl: './account-settings.component.html',
  styleUrls: ['./account-settings.component.css', '../shared_component_style.css']
})
export class AccountSettingsComponent implements OnInit {

  accountServ = inject(AccountService);
  readonly notifiServ = inject(NoitificationService);
  readonly storageServ = inject(SessionStorage);
  readonly localStorageServ = inject(LocalStorageService);

  accountData: AccountShowModel = {
    FirstName: '',
    LastName: '',
    AccountEmail: '',
    AccountName: ''
  };
  accountInformation!: AccountModel;
  accountForm!: FormGroup
  accountPasswordForm!: FormGroup;
  isChecked: boolean = false;

  constructor(private fb: FormBuilder) {}

  async ngOnInit(): Promise<void> {
    this.accountForm = this.fb.nonNullable.group({
      FirstName: ['', [Validators.pattern(/^[a-zA-Z.']+$/)]],
      LastName: ['', [Validators.pattern(/^[a-zA-Z.']+$/)]],
      AccountName: ['', [Validators.pattern(/^[a-zA-Z0-9_.']+$/)]],
      AccountEmail: ['', [Validators.email]]
    });
    this.accountPasswordForm = this.fb.nonNullable.group({
      NewPassword: [{value: '', disabled: true}, [Validators.required]],
      OldPassword: [{value: '', disabled: true}, [Validators.required]]
    });

    const accountObj = this.storageServ.getItem("account_data");
    
    if (accountObj) {
      this.accountData = JSON.parse(accountObj);
    } else {
      this.accountData = await this.accountServ.fetchAccountData();
      console.log(this.accountData);
      this.storageServ.setItem("account_data", JSON.stringify(this.accountData));
    }
  }

  async Update() {
    if (!(this.accountForm.value.FirstName == "" && this.accountForm.value.LastName == "" && this.accountForm.value.AccountName == "" && this.accountForm.value.AccountEmail == "")) {
      this.accountServ.updateAccountData(this.accountForm.value);
      this.accountData.AccountEmail = this.accountForm.value.AccountEmail !== '' ? this.accountForm.value.AccountEmail : this.accountData.AccountEmail;
      this.accountData.AccountName = this.accountForm.value.AccountName !== '' ? this.accountForm.value.AccountName : this.accountData.AccountName;
      this.accountData.FirstName = this.accountForm.value.FirstName !== '' ? this.accountForm.value.FirstName : this.accountData.FirstName;
      this.accountData.LastName = this.accountForm.value.LastName !== '' ? this.accountForm.value.LastName : this.accountData.LastName;
      this.storageServ.setItem("account_data", JSON.stringify(this.accountData));
      this.accountForm.reset();
    }
    else {
      this.notifiServ.openSnackbar("Unable to submit empty form");
    }
  }

  setPasswordInput() {
    if (!this.isChecked) {
      this.accountPasswordForm.controls['NewPassword'].enable();
      this.accountPasswordForm.controls['OldPassword'].enable();
    }
    else {
      this.accountPasswordForm.controls['NewPassword'].disable();
      this.accountPasswordForm.controls['OldPassword'].disable();
      this.accountPasswordForm.reset();
    }
  }

  changePassword() {
    if (this.accountPasswordForm.valid) {
      const payload = {
        OldPassword: this.accountPasswordForm.value.OldPassword,
        NewPassword: this.accountPasswordForm.value.NewPassword,
        token: this.localStorageServ.getItem('token')
      };
      this.accountServ.changeAccountPassword(payload).subscribe(() => {
          this.accountPasswordForm.reset();
          this.notifiServ.openSnackbar("Password Changed");
      });
    }
    else {
      if (!this.accountPasswordForm.controls['NewPassword'].valid && !this.accountPasswordForm.controls['OldPassword'].valid) {
        this.accountPasswordForm.markAllAsTouched();
        this.notifiServ.openSnackbar("Please fill in the password form");
      }
      else if (!this.accountPasswordForm.controls['NewPassword'].valid) {
        this.notifiServ.openSnackbar("Invalid new password");
      }
      else if (!this.accountPasswordForm.controls['OldPassword'].valid) {
        this.notifiServ.openSnackbar("Invalid old password");
      }
    }
  }
}