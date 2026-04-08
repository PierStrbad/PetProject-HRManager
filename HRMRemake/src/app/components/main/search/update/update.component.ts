import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { CandidateService } from '../../../../services/candidate/candidate.service';
import { InterviewService } from '../../../../services/interview/interview.service';
import { HttpClientModule } from '@angular/common/http';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatSelectModule } from '@angular/material/select';
import { CommonModule } from '@angular/common';
import { provideNativeDateAdapter } from '@angular/material/core';
import { MatExpansionModule } from '@angular/material/expansion';
import { CandidateModel } from '../../../../models/candidateModel';
import { ActivatedRoute, Router } from '@angular/router';
import { InterviewModel } from '../../../../models/interviewModel';
import { NoitificationService } from '../../../../services/notification/noitification.service';
import { AccountService } from '../../../../services/account/account.service';
import { SessionStorage } from '../../../../services/storageServices/session/session-storage.service';

@Component({
  selector: 'app-update',
  standalone: true,
  providers: [provideNativeDateAdapter()],
  imports: [HttpClientModule, FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInput, 
    MatButtonModule, MatIconModule, MatDatepickerModule, MatSelectModule, CommonModule, HttpClientModule, MatExpansionModule, FormsModule],
  templateUrl: './update.component.html',
  styleUrl: './update.component.css'
})
export class UpdateComponent implements OnInit{
  accountService = inject(AccountService);
  readonly storageserv = inject(SessionStorage);
  serviceInterview = inject(InterviewService);
  readonly notifiServ = inject(NoitificationService);

  interviews: any[] = [];
  candidate: any;

  hasMoreInterviews: boolean = false;
  haveInterview: boolean = false;

  selectedValue: string = '';
  candidateID: number = 0;
  selected = "";

  modelCandidate!: CandidateModel;
  modelInterview!: InterviewModel;

  candidateF!: FormGroup; 
  interviewF!: FormGroup;

  constructor(private serviceCandidate: CandidateService, 
            private fb: FormBuilder,
            private route: ActivatedRoute,
            public router: Router)
            { 
              this.route.queryParams.subscribe(params => {
                const ID = JSON.parse(params["data"]);
                this.candidateID = Number(ID);
                console.log(this.candidateID);
              });
            }

  ngOnInit(): void {
    this.candidateF = this.fb.nonNullable.group({
      FirstName: [''],
      LastName: [''],
      Email: [''],
      DateOfBirth: [''],
      EmploymentStatus: [''],
      Education: [''],
      EducationInstitution: [''],
      Occupation: ['']
    });

    this.interviewF = this.fb.nonNullable.group({
      Position: [''],
      DateOfApplication: [''],
      DateOfInterview: [''],
      Comment: [''],
      Interests: [''],
      CandidateGrade: [''],
      Employed: [''],
      StartOfEmployment: [{value: '', disabled: true}]
    });
    this.getCandidateData();
  }

  changeInputState(): void {
    if (this.selected == "YES") {
      this.interviewF.get('StartOfEmployment')?.enable();
    }
    else {
      this.interviewF.get('StartOfEmployment')?.disable();
    }
  }

  getCandidateData(): void {
    this.serviceCandidate.FindCandidateInfo(this.candidateID).subscribe({
      next: (resultCandidate) => {
          this.candidate = resultCandidate;
          this.selectedValue = this.candidate[0].Employment;
          this.serviceInterview.GetCandidateInterview(this.candidateID).subscribe(
          {
            next: (resultInterview) => { 
                          this.interviews = resultInterview.Interviews;
                          if(this.interviews.length >= 1)
                            this.haveInterview = true;
                        },
            error: () => {}
          }
      )},
      error: () => {}
    });
  }

  updateCandidate(): void{
    this.modelCandidate = {
      firstName: this.candidateF.value.FirstName,
      lastName: this.candidateF.value.LastName,
      email: this.candidateF.value.Email,
      date_of_birth: (this.candidateF.value.DateOfBirth != 0) ? new Date(this.candidateF.value.DateOfBirth).toLocaleDateString('en-CA') : new Date(this.candidate[0].Date_of_birth.slice(0,10) + " 00:00:00").toLocaleDateString('en-CA'),
      occupation: this.candidateF.value.Occupation,
      employment: this.candidateF.value.EmploymentStatus,
      level_of_education: this.candidateF.value.Education,
      educationInstitution: this.candidateF.value.EducationInstitution
    }

    this.serviceCandidate.UpdateCandidate(this.candidateID, this.modelCandidate).subscribe({
      next: () => {
        this.getCandidateData();
        this.storageserv.removeItem("paging");
        this.storageserv.removeItem("stored_candidates");
        this.notifiServ.openSnackbar("Candidate is successfully updated!");
        this.candidateF.reset();
      },
      error: () => {}
    });
  }

  public async deleteCandidate(id: number): Promise<void> {
    await this.serviceCandidate.DeleteCandidate(id);

    this.storageserv.removeItem("paging");
    this.storageserv.removeItem("stored_candidates");

    this.router.navigateByUrl('/home-page/search');
  }

  updateInterview(interviewId: string): void {

    if (this.interviewF.value.Employed == "YES" && this.interviewF.value.StartOfEmployment.length <= 1) {
      this.notifiServ.openSnackbar("Please enter the start date of employment");
      return;
    }
    this.modelInterview = {
      position: this.interviewF.value.Position,
      date_of_application: (this.interviewF.value.DateOfApplication != 0) ? new Date(this.interviewF.value.DateOfApplication).toLocaleDateString('en-CA') : "",
      date_of_interview: (this.interviewF.value.DateOfInterview != 0) ? new Date(this.interviewF.value.DateOfInterview).toLocaleDateString('en-CA') : "",
      comment: this.interviewF.value.Comment,
      interests: this.interviewF.value.Interests,
      grade: this.interviewF.value.CandidateGrade,
      employment: (this.interviewF.value.Employed == "YES") ? true : false,
      date_of_employment: (this.interviewF.value.Employed == "YES") ? new Date(this.interviewF.value.StartOfEmployment).toLocaleDateString('en-CA') : "",
    }

    this.serviceInterview.UpdateInterview(interviewId, this.modelInterview).subscribe({
      next: () => {
        this.getCandidateData();
        this.storageserv.removeItem("paging");
        this.storageserv.removeItem("stored_candidates");
        this.notifiServ.openSnackbar("Interview is successfully updated!");
        this.interviewF.reset();
      },
      error: () => {}
    });
  }

  public async deleteInterview(id: string){
    await this.serviceInterview.DeleteInterview(id);

    this.storageserv.removeItem("paging");
    this.storageserv.removeItem("stored_candidates");

    location.reload();
  }

}