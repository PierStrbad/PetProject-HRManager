import { HttpErrorResponse, HttpHandlerFn, HttpRequest } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { NoitificationService } from '../services/notification/noitification.service';

@Injectable({
  providedIn: 'root'
})
export class ErrorHandlerService {

  constructor(private notifiServ: NoitificationService) { }

  handleError(req: HttpRequest<any>, next: HttpHandlerFn, err: HttpErrorResponse) {
    if (err.status != 500) {
      // Every response message will be included with the error response
      console.log(err.message);

      if(err.error instanceof Blob){
        const reader = new FileReader();

        reader.onloadend = () => {
          const jsonString = reader.result as string;
          const jsonObject = JSON.parse(jsonString);
          this.notifiServ.openSnackbar("Encountered a problem with file reader.");
        };

        reader.readAsText(err.error);
      }
      else {
        if (err.error.Message == undefined || err.error.Message == "") {
          this.notifiServ.openSnackbar("Unable to connect to server");
        }
        else {
          this.notifiServ.openSnackbar(err.error.Message);
        }
      }
    }
    else {
      if(!req.url.includes("LogoutAccount"))
        this.notifiServ.openSnackbar("Encountered a problem, please try again");
    }

    return next(req);
  }
}
