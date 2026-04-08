import { Component, ElementRef, EventEmitter, inject, OnInit, Output, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { RouterModule } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatSelectModule } from '@angular/material/select';
import { provideNativeDateAdapter } from '@angular/material/core';
import { CandidateModel, CreateCandidateInfo } from '../../../models/candidateModel';
import { CandidateService } from '../../../services/candidate/candidate.service';
import { HttpClientModule, HttpErrorResponse, HttpEventType } from '@angular/common/http';
import { InterviewService } from '../../../services/interview/interview.service';
import { InterviewModel } from '../../../models/interviewModel';
import { NoitificationService } from '../../../services/notification/noitification.service';
import { AccountService } from '../../../services/account/account.service';
import { SessionStorage } from '../../../services/storageServices/session/session-storage.service';

@Component({
  selector: 'app-candidate',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInput, 
    MatButtonModule, MatIconModule, RouterModule, MatDatepickerModule, MatSelectModule, CommonModule, HttpClientModule],
  providers: [provideNativeDateAdapter()],
  templateUrl: './candidate.component.html',
  styleUrls: ['./candidate.component.css', '../shared_component_style.css']
})
export class CandidateComponent implements OnInit {
  accountService = inject(AccountService);
  readonly storageServ = inject(SessionStorage);
  serviceCandidate = inject(CandidateService);
  serviceInterview = inject(InterviewService);
  readonly notifiServ = inject(NoitificationService);

  @Output() public onUploadFinished = new EventEmitter();
  response: any = { dbPath: '' };

  @ViewChild('fileInput') fileInput!: ElementRef;
  files: String[] = [];
  clearFiles: boolean = true;
  modelCandidate!: CandidateModel;
  createCandidateInfo!: CreateCandidateInfo;
  modelInterview!: InterviewModel;
  candidateF!: FormGroup;
  interviewF!: FormGroup;

  filepaths: String[] = [];
  folderPath: string = "";
  selected = "";

  constructor(private fb: FormBuilder) { }

  ngOnInit(): void {
    this.candidateF = this.fb.nonNullable.group({
      FirstName: ['', [Validators.required, Validators.pattern(/^[a-zA-Z.' ]+$/)]],
      LastName: ['', [Validators.required, Validators.pattern(/^[a-zA-Z.' ]+$/)]],
      Email: ['', [Validators.required, Validators.email]],
      DateOfBirth: ['', [Validators.required]],
      EmploymentStatus: ['', [Validators.required]],
      Education: ['', [Validators.required, Validators.pattern(/^[a-zA-Z.' ]+$/)]],
      EducationInstitution: ['', [Validators.required, Validators.pattern(/^[a-zA-Z.' ]+$/)]],
      Occupation: ['', [Validators.required]]
    });

    this.interviewF = this.fb.nonNullable.group({
      FullName: ['', [Validators.required, Validators.pattern(/^[a-zA-Z.' ]+$/)]],
      Email: ['', [Validators.required, Validators.email]],
      Position: ['', [Validators.required, Validators.pattern(/^[a-zA-Z.' ]+$/)]],
      DateOfApplication: ['', [Validators.required]],
      DateOfInterview: ['', [Validators.required]],
      Comment: ['', [Validators.required]],
      Interests: ['', [Validators.required]],
      CandidateGrade: ['', [Validators.required]],
      Employed: ['', [Validators.required]],
      StartOfEmployment: [{value: '', disabled: true}]
    });

    this.candidateF.statusChanges.subscribe(() => {
      const check_icon: HTMLElement = document.getElementById('check_candidate_icon') as HTMLElement;
      if (check_icon && this.candidateF.valid) {
        check_icon.style.color = 'rgb(24, 201, 24)';
      } 
      else {
        check_icon.style.color = 'white';
      }
    });

    this.interviewF.statusChanges.subscribe(() => {
      const check_icon: HTMLElement = document.getElementById('check_interview_icon') as HTMLElement;
      if (check_icon && this.interviewF.valid) {
        check_icon.style.color = 'rgb(24, 201, 24)';
      } 
      else {
        check_icon.style.color = 'white';
      }
    });
  }

  changeInputState(): void {
    if (this.selected == "YES") {
      this.interviewF.get('StartOfEmployment')?.enable();
    }
    else {
      this.interviewF.get('StartOfEmployment')?.disable();
    }
  }

  clearList(): void {
    this.files = [];
    this.clearFiles = true;
  }

  async validateCandidateForm(filesFun: any): Promise<void> {
    if (this.candidateF.valid) {
      try {
        await this.uploadFile(filesFun, this.candidateF.value.FirstName, this.candidateF.value.LastName);
  
        this.modelCandidate = {
          firstName: this.candidateF.value.FirstName,
          lastName: this.candidateF.value.LastName,
          email: this.candidateF.value.Email,
          date_of_birth: new Date(this.candidateF.value.DateOfBirth).toLocaleDateString('en-CA'),
          occupation: this.candidateF.value.Occupation,
          employment: this.candidateF.value.EmploymentStatus,
          level_of_education: this.candidateF.value.Education,
          educationInstitution: this.candidateF.value.EducationInstitution
        };
  
        this.createCandidateInfo = {
          candidate: this.modelCandidate,
          filetypes: this.filepaths,
          folderpath: this.folderPath
        };
  
        this.serviceCandidate.AddCandidate(this.createCandidateInfo).subscribe({
          next: () => {
            this.notifiServ.openSnackbar("Added successfully");
            this.storageServ.removeItem("stored_candidates");
            this.storageServ.removeItem("paging");
            this.candidateF.reset();
            this.clearList();

            this.storageServ.removeItem("paging");
            this.storageServ.removeItem("stored_candidates");
          },
          error: () => {}
        });
      } catch (error) {
        console.error('Upload failed:', error);
        this.notifiServ.openSnackbar("File upload failed.");
      }
    } else {
      this.notifiServ.openSnackbar("Form is incomplete");
    }
  }

  validateInterview(): void {
    this.modelInterview = {
      position: this.interviewF.value.Position,
      date_of_application: new Date(this.interviewF.value.DateOfApplication).toLocaleDateString('en-CA'), 
      date_of_interview: new Date(this.interviewF.value.DateOfInterview).toLocaleDateString('en-CA'),
      comment: this.interviewF.value.Comment,
      interests: this.interviewF.value.Interests,
      grade: this.interviewF.value.CandidateGrade,
      employment: (this.interviewF.value.Employed == "NO") ? false : true,
      date_of_employment: (this.interviewF.value.Employed == "NO") ? "" : new Date(this.interviewF.value.StartOfEmployment).toLocaleDateString('en-CA'), 
    }
    
    if (this.interviewF.valid) {
      this.serviceInterview.AddInterview(this.modelInterview, this.interviewF.value.Email)
      .subscribe({
        next: () => {
          this.notifiServ.openSnackbar(`Interview added for ${this.interviewF.get('FullName')?.value}`);
          this.storageServ.removeItem("stored_candidates");
          this.storageServ.removeItem("paging");
          this.interviewF.reset();
        }
      });
    }
    else {
      this.notifiServ.openSnackbar("Warning! Form is incomplete");
    }
  }

  displayFiles(event: Event): void{
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.clearFiles = false;
      for(let i = 0; i < input.files.length; i++) {
        this.files.push(input.files[i].name);
      }
    }
  }

  public uploadFile = (filesFun: any, candidateFristName: string, candidateLastName: string): Promise<any> => {
    return new Promise((resolve, reject) => {
      if (filesFun.length === 0) {
        reject('No files to upload');
        return;
      }
  
      let fileToUpload: File[] = filesFun;
      const formData = new FormData();
  
      Array.from(fileToUpload).map((file, index) => {
        const folderName: string = candidateFristName + candidateLastName;
        formData.append("file" + index, file, folderName + "|" + file.name);
      });
  
      this.serviceCandidate.UploadFile(formData, { reportProgress: true, observe: "events" }).subscribe({
        next: event => {
          if (event.type === HttpEventType.Response) {
            console.log("Upload successful");
            this.onUploadFinished.emit(event.body);
            this.response = event;
            this.filepaths = this.response.body.Types;
            this.folderPath = this.response.body.Filepath;
            console.log(this.response.body.Filepath);
            console.log(this.response.body.Types);
  
            resolve(event.body);
          }
        },
        error: (err: HttpErrorResponse) => {
          console.log(err);
          reject(err);
        }
      });
    });
  };  
}
