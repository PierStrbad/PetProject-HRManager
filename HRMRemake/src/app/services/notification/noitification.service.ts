import { Injectable } from '@angular/core';
import { MatSnackBar, MatSnackBarHorizontalPosition, MatSnackBarRef, MatSnackBarVerticalPosition } from '@angular/material/snack-bar';
import { NotificationComponent } from '../../components/notification/notification.component';

@Injectable({
  providedIn: 'root'
})
export class NoitificationService {

  private _message: string = "";
  horizontalPosition: MatSnackBarHorizontalPosition = 'end';
  verticalPosition: MatSnackBarVerticalPosition = 'top';
  private currentSnackBarRef: MatSnackBarRef<NotificationComponent> | null = null;

  constructor(private snackBar: MatSnackBar) { }

  openSnackbar(message: string): void {
    this._message = message;
    this.currentSnackBarRef = this.snackBar.openFromComponent(NotificationComponent, {
      horizontalPosition: this.horizontalPosition,
      verticalPosition: this.verticalPosition,
      duration: 5 * 1000
    })
  }

  closeSnackbar(): void {
    if (this.currentSnackBarRef) {
      this.currentSnackBarRef.dismiss();
      this.currentSnackBarRef = null;
    }
  }

  getSnackBarRef(): MatSnackBarRef<NotificationComponent> | null {
    return this.currentSnackBarRef;
  }

  getMessage() {
    return this._message;
  }
}
