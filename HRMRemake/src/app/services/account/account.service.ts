import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AccountResetPasswordModel, AccountShowModel, AccoutLoginModel } from '../../models/accountModel';
import { lastValueFrom, Observable } from 'rxjs';
import { TokenModel } from '../../models/tokenModel';
import { jwtDecode, JwtPayload } from 'jwt-decode';
import { WritableSignal , signal } from '@angular/core';
import { NoitificationService } from '../notification/noitification.service';
import { SessionStorage } from '../storageServices/session/session-storage.service';
import { LocalStorageService } from '../storageServices/local/local-storage.service';

@Injectable({
  providedIn: 'root'
})
export class AccountService {

  private readonly sessionStorageServ = inject(SessionStorage);
  private readonly localStorageServ = inject(LocalStorageService);
  private readonly notifiServ = inject(NoitificationService);

  // 7033 - in host
  // 8080 - in container
  private baseURL: string = "http://localhost:8080/api/Account";
  // private baseURL: string = "http://hrmanagerapi.local:8118/api/Account";

  public userPayload: WritableSignal<any> = signal<any>(null);
  public isAccountAdmin: WritableSignal<boolean> = signal<boolean>(false);
  public isAccountSuperAdmin: WritableSignal<boolean> = signal<boolean>(false);

  test: WritableSignal<string> = signal("");

  constructor(private http: HttpClient) { }

  storeNewTokens(newTokens: any): void {
    this.localStorageServ.setItem('token', newTokens.Token);
    this.localStorageServ.setItem('refreshToken', newTokens.RefreshToken);
  }

  getAccountToken(): string {
    return this.localStorageServ.getItem('token') ?? "";
  }
  getAccountRefreshToken(): string {
    return this.localStorageServ.getItem('refreshToken') ?? "";
  }

  async isLoggedIn(): Promise<boolean> {
    if (!!this.userPayload()) {
      return true;
    }
    return false;
  }

  async loadAuthStatus(): Promise<boolean> {
    const token = this.getAccountToken();
    const refreshToken = this.getAccountRefreshToken();

    if (!!token && !!refreshToken) {
      this.userPayload.set(this.decodedToken(token));
      if (this.userPayload().role === "superadmin") {
        this.isAccountAdmin.update(value => value = true);
        this.isAccountSuperAdmin.update(value => value = true);
      }
      else if (this.userPayload().role.includes("admin")) {
        this.isAccountAdmin.update(value => value = true);
      }
      return true;
    }
    return false
  }

  async fetchUsers(): Promise<any>{
    try {
      const response = await lastValueFrom(
        this.http.get<any>(`${this.baseURL}/GetUsers`)
      );
      return response.Users;
    }
    catch (error) {
      console.log('Failed to fetch users from /GetUsers: \n', error);
      return null;
    }
  }

  async fetchAllUsers(): Promise<any>{
    try {
      const response = await lastValueFrom(
        this.http.get<any>(`${this.baseURL}/GetAllUsersWithRole`)
      );
      return response.Users;
    }
    catch (error) {
      console.log('Failed to fetch users from /GetAllUsersWithRole: \n', error);
      return null;
    }
  }

  deleteUserAccount(id: string): Observable<any>{
    return this.http.delete<any>(`${this.baseURL}?account_id=${id}`);
  }

  changePermission(account_id: string, permissionValue: boolean): Observable<any>{
    return this.http.patch<any>(`${this.baseURL}/ChagePermission?account_id=${account_id}&permissionValue=${permissionValue}`, null);
  }

  addNewUser(email: string, role_id: number): Observable<any>{
    return this.http.post<any>(`${this.baseURL}/create-user?email=${email}&role_level=${role_id}`, null);
  }

  async fetchSendingMail(): Promise<string> {
    try {
      const response = await lastValueFrom(
        this.http.get<any>(`${this.baseURL}/GeSendingMail`)
      );
      return response[0].SendingMail;
    }
    catch (error) {
      console.log('Failed to get email from /GeSendingMail: \n', error);
      return '';
    }
  }

  updateSendingMail(email: string, password: string): Observable<any>{
    const body = { password }; 
    
    return this.http.patch<any>(
      `${this.baseURL}/UpdateSendingMail?email=${email}`,
      body, 
      {
        headers: {
          'Content-Type': 'application/json'
        }
      }
    );
  }

  async fetchAccountData(): Promise<AccountShowModel> {
    try {
      const result: any = await lastValueFrom(
        this.http.get<any>(`${this.baseURL}/GetAccount`)    
      );
      return result.AccountData[0];
    }
    catch (error) {
      console.log('Failed to get account from /GetAccount: \n', error);
      return {
        FirstName: '',
        LastName: '',
        AccountEmail: '',
        AccountName: ''
      };
    }
  }

  async login(accountData: AccoutLoginModel): Promise<any> 
  {
    let result: any = null;
    try 
    {
      result = await lastValueFrom(
        this.http.post<any>(`${this.baseURL}/AuthenticateAccount`, accountData)
      );
      return result;
    }
    catch (error) {
      console.log('Failed to authenticate account from /AuthenticateAccount: \n', error);
      return null;
    }
  }

  logout(): void {
    this.http.patch<void>(`${this.baseURL}/LogoutAccount`, null).subscribe(() => {
      this.localStorageServ.clear();
      this.sessionStorageServ.clear();
      this.isAccountAdmin.update(value => value = false);
      this.isAccountSuperAdmin.update(value => value = false);
    });
  }

  refreshToken(): Observable<TokenModel> {
    const tokens: TokenModel = {
      Token: this.getAccountToken(),
      RefreshToken: this.getAccountRefreshToken()
    }
    return this.http.patch<TokenModel>(`${this.baseURL}/Refresh`, tokens);
  }

  decodedToken(token: string): any {
    return jwtDecode<JwtPayload>(token);
  }

  updateAccountData(accountInfo: AccountShowModel): void {
    this.http.patch<any>(`${this.baseURL}/UpdateAccount`, accountInfo).subscribe((res: any) => {
      this.notifiServ.openSnackbar(res.Message);
    });
  }

  changeAccountPassword(payload: any): Observable<any> {
    return this.http.patch<any>(`${this.baseURL}/password/change`, payload);
  }

  requestResetCode(email: string): Observable<any> {
    return this.http.get<any>(`${this.baseURL}/request-code?accountEmail=${email}`);
  }

  resetAccountPassword(payload: AccountResetPasswordModel) {
    return this.http.patch<any>(`${this.baseURL}/password/reset`, payload);
  }
}