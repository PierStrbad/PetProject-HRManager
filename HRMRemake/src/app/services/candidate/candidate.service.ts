import { HttpClient } from '@angular/common/http';
import { Injectable, WritableSignal } from '@angular/core';
import { lastValueFrom, Observable, Subject } from 'rxjs';
import { CandidateModel, CreateCandidateInfo } from '../../models/candidateModel';
import { signal } from '@angular/core';
import { NoitificationService } from '../notification/noitification.service';

@Injectable({
  providedIn: 'root'
})
export class CandidateService {

  // 7033 - in host
  // 8080 - in container
  private baseUrl: string = "http://localhost:8080/api/CandidateData";
  private baseUrlFile: string = "http://localhost:8080/api/";
  // private baseUrl: string = "http://hrmanagerapi.local:8118/api/CandidateData";
  // private baseUrlFile: string = "http://hrmanagerapi.local:8118/api/";

  resulstLength = signal<number>(0);
  loadingResults: WritableSignal<boolean> = signal<boolean>(true);
  constructor(private http: HttpClient, private notifiServ: NoitificationService) { }

  public AddCandidate(model: CreateCandidateInfo): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/CreateCandidate`, model);
  }

  public FindCandidateInfo(candidateID: number): Observable<any>{
    return this.http.get<void>(`${this.baseUrl}/CandidateInfo?candidateID=${candidateID}`);
  }

  async fetchCandidateBySearchParameter(searchParam: string, gradeParam: string, dateFromAppParam: string, dateToAppParam: string, 
    dateFromInterParam: string, dateToInterParams: string, pageSize: number, pageIndex: number) {
    try {
      const reqeustBody = {
        searchParameter: searchParam,
        searchParameterGrade: gradeParam,
        Date_of_application_Start: isNaN(Date.parse(dateFromAppParam)) ? '' : dateFromAppParam,
        Date_of_application_End: isNaN(Date.parse(dateToAppParam)) ? '' : dateToAppParam,
        Date_of_interview_Start: isNaN(Date.parse(dateFromInterParam)) ? '' : dateFromInterParam,
        Date_of_interview_End: isNaN(Date.parse(dateToInterParams)) ? '' : dateToInterParams
      }
      const response = await lastValueFrom(
        this.http.post<{ Data: any[]; numOfCandidates: number; }>(`${this.baseUrl}/SearchCandidates?pageSize=${pageSize}&pageNumber=${pageIndex}`, reqeustBody)
      );
      console.log(response);
      this.loadingResults.update(value => value = false);
      this.resulstLength.update(value => value = response.numOfCandidates);
      return response.Data;
    }
    catch (error) {
      console.log('Failed to fetch candidates from /SearchCandidates: \n', error);
      return [];
    }
  }

  public UpdateCandidate(candidateID: number, candidate: CandidateModel): Observable<any>{
    return this.http.put<any>(this.baseUrl + "/UpdateCandidate?candidateID=" + candidateID, candidate);
  }

  public UploadFile(formData: FormData, body: any): Observable<any>{
   return this.http.post<any>(this.baseUrlFile + "CandidateFiles", formData, body);
  }

  public DownloadFile(id: number): Observable<Blob>{
    return this.http.get(this.baseUrlFile + "CandidateFiles?id=" + id, { responseType: 'blob' });
  }

  public async DeleteCandidate(id: number): Promise<any>{
    try {
      const response = await lastValueFrom(
        this.http.delete<any>(this.baseUrl + "?id=" + id)
      );
      this.notifiServ.openSnackbar("Candidate deleted successfully!");
      return response.Data;
    }
    catch (error) {
      console.log('Failed to delete: \n', error);
      return null;
    }
  }
}
