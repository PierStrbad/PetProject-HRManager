import { AfterViewInit, Component, OnInit, ViewChild, inject, signal } from '@angular/core';
import { AccountService } from '../../../services/account/account.service';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { AccountModel } from '../../../models/accountModel';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatSelectModule } from '@angular/material/select';
import {MatCheckboxModule} from '@angular/material/checkbox';
import { NoitificationService } from '../../../services/notification/noitification.service';
import { HttpClientModule } from '@angular/common/http';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { SessionStorage } from '../../../services/storageServices/session/session-storage.service';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [MatTableModule, MatPaginatorModule, CommonModule, FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInput, 
    MatButtonModule, MatIconModule, MatExpansionModule, MatSelectModule, MatCheckboxModule, HttpClientModule],
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.css', '../shared_component_style.css']
})
export class UsersComponent implements OnInit, AfterViewInit{
  accountService = inject(AccountService);
  readonly storageserv = inject(SessionStorage);
  readonly notifiServ = inject(NoitificationService);

  userColumns: string[] = ['role', 'fullname', 'username', 'email', 'permission', 'status', 'delete'];
  dataSource = new MatTableDataSource<AccountModel>([]);

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  currentMail: string = "";
  accountInfo!: FormGroup;
  sendingMailInfo!: FormGroup;
  hide = signal(true);

  constructor(private fb: FormBuilder) {}
  
  async ngOnInit(): Promise<void> {
    this.accountInfo = this.fb.nonNullable.group({
      Email: ['', [Validators.required, Validators.email]],
      Role: ['']
    });
    this.sendingMailInfo = this.fb.nonNullable.group({
      Email: ['', [Validators.required, Validators.email]],
      Password: ['', Validators.required]
    });

    await this.getUsers();
    await this.getEmail();
  }

  async getUsers(): Promise<void> {
    const UsersObj = this.storageserv.getItem("stored_users");
    if (UsersObj) {
      this.dataSource.data = JSON.parse(UsersObj);
    } else {
      if(this.accountService.isAccountSuperAdmin())
      {
        const data = await this.accountService.fetchAllUsers();
        this.dataSource.data = data;
        this.storageserv.setItem("stored_users", JSON.stringify(data))
      } else {
        const data = await this.accountService.fetchUsers();
        this.dataSource.data = data;
        this.storageserv.setItem("stored_users", JSON.stringify(data))
      }
    }
    console.log(this.dataSource.data);
  }

  async getEmail(): Promise<void> {
    const emailObj = this.storageserv.getItem("stored_email");
    if (emailObj) {
      this.currentMail = emailObj;
    } else {
      this.currentMail = await this.accountService.fetchSendingMail();
      this.storageserv.setItem("stored_email", this.currentMail);
    }
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  validateAccountInfoForm(): void {
    if (this.accountInfo.valid) {
      if(!this.accountService.isAccountSuperAdmin())
        this.accountInfo.value.Role = "3";

      this.accountService.addNewUser(this.accountInfo.value.Email, this.accountInfo.value.Role).subscribe({
        next: async () => {
          this.notifiServ.openSnackbar("User added successfully!");
          this.accountInfo.reset();
          this.storageserv.removeItem('stored_users');
          await this.getUsers();
        },
        error: () => { }
      })
    }  
    else{
      this.notifiServ.openSnackbar("Form is invalid!");
    }
  }

  validateSendingMailForm(): void {
    if (this.sendingMailInfo.valid) {
      this.accountService.updateSendingMail(this.sendingMailInfo.value.Email, this.sendingMailInfo.value.Password).subscribe({
        next: () => {
          this.notifiServ.openSnackbar("Successfully updated sending mail!");
          this.currentMail = this.sendingMailInfo.value.Email;
          this.sendingMailInfo.reset();
          this.storageserv.setItem("stored_email", this.currentMail);
        },
        error: () => { }
      });
    }  
    else{
      this.notifiServ.openSnackbar("Form is invalid!");
    }
  }

  deleteUser(id: string): void {
    this.accountService.deleteUserAccount(id).subscribe({
      next: async () => {
        this.notifiServ.openSnackbar("User deleted successfully!");
        if(this.accountService.isAccountSuperAdmin())
        {
          this.dataSource.data = [...await this.accountService.fetchAllUsers()];
          const data = await this.accountService.fetchAllUsers();
          this.dataSource.data = [...data];
          this.storageserv.setItem("stored_users", JSON.stringify(data))
        }
        else
        {
          this.dataSource.data = [...await this.accountService.fetchUsers()];
          const data = await this.accountService.fetchAllUsers();
          this.dataSource.data = [...data];
          this.storageserv.setItem("stored_users", JSON.stringify(data))
        }
      },
      error: () => { }
    });
  }

  clickEvent(event: MouseEvent) {
    this.hide.set(!this.hide());
    event.stopPropagation();
  }

  update(hasPermission: boolean, id: string) {
    this.accountService.changePermission(id, hasPermission).subscribe(() => {
      this.notifiServ.openSnackbar("User permission successfully changed!");
      this.dataSource.data.forEach(el => {
        if (el.Id === id) {
          el.AccountHasPermission = hasPermission;
          this.storageserv.setItem("stored_users", JSON.stringify(this.dataSource.data));
        }
      });
    })
  }
}
