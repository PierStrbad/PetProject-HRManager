import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { lastValueFrom, Observable } from 'rxjs';
import { InterviewModel } from '../../models/interviewModel';
import { NoitificationService } from '../notification/noitification.service';


@Injectable({
  providedIn: 'root'
})
export class InterviewService {

  // 7033 - in host
  // 8080 - in container
  private baseUrl: string = "http://localhost:8080/api/Interview";
  // private baseUrl: string = "http://hrmanagerapi.local:8118/api/Interview";

  constructor(private http: HttpClient,  private notifiServ: NoitificationService) { }

  requestedOptions: any = {
    withCredentials: false,
  }

  public AddInterview(model: InterviewModel, email: string): Observable<void>{
    return this.http.post<void>(`${this.baseUrl}?email=${email}`, model);
  }

  public GetCandidateInterview(candidateID: number): Observable<any>{
    return this.http.get<any>(`${this.baseUrl}/CandidateInterview?candidateID=${candidateID}`);
  }

  public UpdateInterview(id: string, interview: InterviewModel){
    return this.http.put<any>(`${this.baseUrl}/UpdateInterview?id=${id}`, interview);
  }

   public async DeleteInterview(id: string): Promise<any>{
      try {
        const response = await lastValueFrom(
          this.http.delete<any>(this.baseUrl + "?id=" + id)
        );
        this.notifiServ.openSnackbar("Interview deleted successfully!");
        return response.Data;
      }
      catch (error) {
        throw error;
      }
    }
}
