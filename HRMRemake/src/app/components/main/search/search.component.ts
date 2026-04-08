import { AfterViewInit, Component, computed, ElementRef, HostListener, inject, Input, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule, Location } from '@angular/common';
import { MatInput } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { Router, RouterModule } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatSelectChange, MatSelectModule } from '@angular/material/select';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatProgressSpinner } from '@angular/material/progress-spinner';
import { CandidateService } from '../../../services/candidate/candidate.service';
import { HttpClientModule } from '@angular/common/http';
import { InterviewService } from '../../../services/interview/interview.service';
import { provideNativeDateAdapter } from '@angular/material/core';
import { animate, state, style, transition, trigger } from '@angular/animations';
import { saveAs } from 'file-saver';
import { SessionStorage } from '../../../services/storageServices/session/session-storage.service';
import { NoitificationService } from '../../../services/notification/noitification.service';

@Component({
  selector: 'app-search',
  standalone: true,
  providers: [Location, provideNativeDateAdapter()],
  animations: [
    trigger('interviewsExpand', [
      state('collapsed,void', style({height: '0px', minHeight: '0'})),
      state('expanded', style({height: '*'})),
      transition('expanded <=> collapsed', animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)'))
    ])
  ],
  imports: [
    FormsModule, ReactiveFormsModule, MatFormFieldModule, MatInput, MatProgressSpinner,
    MatButtonModule, MatIconModule, RouterModule, MatDatepickerModule, MatSelectModule,
    CommonModule, MatExpansionModule, MatPaginatorModule, MatTableModule, MatSortModule, HttpClientModule],
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.css', '../shared_component_style.css']
})
export class SearchComponent implements AfterViewInit, OnInit {
  candidateServ = inject(CandidateService);
  InterviewService = inject(InterviewService);
  readonly storageserv = inject(SessionStorage);
  readonly notifiServ = inject(NoitificationService);

  @ViewChild('paginator', {static: true}) paginator!: MatPaginator;
  @ViewChild('input') inputField!: ElementRef<HTMLInputElement>;
  @ViewChild(MatSort) sort!: MatSort;

  @Input() currentPage: number = 0;
  @Input() pageSize: number = 5;
  @Input() totalItems: number = 0;

  isLoadingResults = computed(() => this.candidateServ.loadingResults());
  displayedColumns: string[] = ['fullName', 'email', 'occupation', 'employment', 'education', 'download', 'delete'];
  interviewDisplayedColumns: string[] = ['position', 'grade', 'applicationDate', 'interviewDate', 'employmentDate' ,'employment'];
  columnsToDisplayWithExpand = [...this.displayedColumns, 'interviews']
  expandedInterviews: any | null;
  dataSource = new MatTableDataSource<any>([]);

  searchParameter = computed(() => {
    const searchParamsObj = this.storageserv.getItem("search_parameter");
    if (searchParamsObj)
      return searchParamsObj;
    else
      return '';
  });

  searchByApplicationForm!: FormGroup;
  searchByInterviewForm!: FormGroup;
  selectedGradeValue: string | null = null;
  expandSearchPanel: boolean = false;

  constructor(private fb: FormBuilder, private elRef: ElementRef, private router: Router) {
    this.searchByApplicationForm = this.fb.nonNullable.group({
      FromDate: [''],
      ToDate: ['']
    });
    this.searchByInterviewForm = this.fb.nonNullable.group({
      FromDate: [''],
      ToDate: ['']
    });
  }

  async setTableToDefalutValues(): Promise<void> 
  {
    const dataObj = this.storageserv.getItem("stored_candidates");
    const pagingObj = this.storageserv.getItem("paging");

    if (dataObj && pagingObj) 
    {
      this.dataSource.data = JSON.parse(dataObj);
      const paging = JSON.parse(pagingObj);

      this.totalItems = paging.totalItems;
      this.pageSize = paging.pageSize;
      this.currentPage = paging.currentPage;
      this.candidateServ.loadingResults.update(val => val = false);
    } else {
      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", "", "", "", "", this.pageSize, this.currentPage + 1);
      this.totalItems = this.candidateServ.resulstLength();
      const pagingObj = {
        pageSize: this.pageSize,
        currentPage: this.currentPage,
        totalItems: this.totalItems
      }
      this.storageserv.setItem("stored_candidates", JSON.stringify(this.dataSource.data));
      this.storageserv.setItem("paging", JSON.stringify(pagingObj));
    }
  }

  async ngOnInit(): Promise<void> {
    await this.setTableToDefalutValues();
    await this.updateTablePage(null);
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  @HostListener('document:click', ['$event'])
  handleClick(event: MouseEvent): void {
    const clickedSearchInput = this.elRef.nativeElement.querySelector('.search-input')?.contains(event.target);
    const clickedSearchPanel = this.elRef.nativeElement.querySelector('.search-panel')?.contains(event.target);
    const calendar_span = document.querySelector('.mat-calendar-body-cell-content');
    const calendar_button = document.querySelector('.mat-calendar-body-cell');
    if (!(clickedSearchInput || clickedSearchPanel) && !(calendar_span || calendar_button) && this.expandSearchPanel) {
      this.expandSearchPanel = !this.expandSearchPanel;
    }
  }

  async updateTablePage(event: PageEvent | null) 
  {
    let fromApplicationDate = "", toApplicationDate = "", fromInterviewDate = "", toInterviewDate = "";

    if (event) {
      this.pageSize = event.pageSize;
      this.currentPage = event.pageIndex;
    }
    this.candidateServ.loadingResults.update(value => value = true);

    // Fetch all of the search data from the session storage
    const search_parameter: string = this.storageserv.getItem("search_parameter") ?? "";
    const grade_parameter: string = this.storageserv.getItem("grade_option") ?? "";
    const application_dates = this.storageserv.getItem("date_of_application");
    const interview_dates = this.storageserv.getItem("date_of_interview");

    this.selectedGradeValue = grade_parameter;
    
    // Check if application dates exist
    if (application_dates) 
    {
      fromApplicationDate = new Date(JSON.parse(application_dates).FromDate).toLocaleDateString('en-CA');
      toApplicationDate = new Date(JSON.parse(application_dates).ToDate).toLocaleDateString('en-CA');
      this.searchByApplicationForm.get('FromDate')?.setValue(new Date(fromApplicationDate).toLocaleDateString('en-CA'));
      this.searchByApplicationForm.get('ToDate')?.setValue(new Date(toApplicationDate).toLocaleDateString('en-CA'));
    }

    // Check if interview dates exist
    if (interview_dates)
    {
      fromInterviewDate = new Date(JSON.parse(interview_dates).FromDate).toLocaleDateString('en-CA');
      toInterviewDate = new Date(JSON.parse(interview_dates).ToDate).toLocaleDateString('en-CA');
      this.searchByInterviewForm.get('FromDate')?.setValue(new Date(fromInterviewDate).toLocaleDateString('en-CA'));
      this.searchByInterviewForm.get('ToDate')?.setValue(new Date(toInterviewDate).toLocaleDateString('en-CA'));
    }
    
    // Set the data of the table by the search parameter - the part of the current problem
    this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter(search_parameter, grade_parameter, fromApplicationDate, toApplicationDate, fromInterviewDate, toInterviewDate, this.pageSize, this.currentPage + 1);
    // Add/Update the session storage
    this.updateStorage();
  }

  async clearInput(event: MouseEvent) {
    event.stopPropagation();
    this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", "", "", "", "", this.pageSize, this.currentPage + 1);
    this.totalItems = this.candidateServ.resulstLength();
    this.updateStorage();
    this.clearAllParameters();
    const pagingInStorage = this.storageserv.getItem("paging");
    if (pagingInStorage) {
      const parsed = JSON.parse(pagingInStorage);
      const pagingObj = {
        pageSize: 5,
        currentPage: 0,
        totalItems: parsed.totalItems
      };
      this.storageserv.setItem("paging", JSON.stringify(pagingObj));
    }
    if (this.expandSearchPanel)
      this.expandSearchPanel = false;
  }
  
  clearAllParameters() {
    this.inputField.nativeElement.value = '';
    this.selectedGradeValue = null;
    this.searchByApplicationForm.reset();
    this.searchByInterviewForm.reset();
    this.storageserv.removeItem("search_parameter");
    this.storageserv.removeItem("grade_option");
    this.storageserv.removeItem("date_of_application");
    this.storageserv.removeItem("date_of_interview");
  }

  async executeSearch(event: KeyboardEvent) {
    if (event.key === "Enter" && this.inputField.nativeElement.value !== '') {
      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter(this.inputField.nativeElement.value, "", "", "", "", "", this.pageSize, this.currentPage + 1);
      this.totalItems = this.candidateServ.resulstLength();
      if (this.expandSearchPanel)
        this.expandSearchPanel = !this.expandSearchPanel;

      this.storageserv.setItem("search_parameter", this.inputField.nativeElement.value);
    } 
    else if (event.key === "Backspace" && this.inputField.nativeElement.value.length < 1) 
    {
      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", "", "", "", "", this.pageSize, this.currentPage + 1);
      this.totalItems = this.candidateServ.resulstLength();
      this.storageserv.removeItem("search_parameter");
      this.updateStorage();
      if (this.expandSearchPanel)
        this.expandSearchPanel = !this.expandSearchPanel;
    }
  }

  async gradeOption(event: MatSelectChange) {
    console.log(event.value);
    this.pageSize = 5;
    this.currentPage = 0;
    if (event.value) {
      this.storageserv.setItem("grade_option", event.value);
      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", event.value, "", "", "", "", this.pageSize, this.currentPage + 1);
    } else {
      this.storageserv.removeItem("grade_option")
      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", "", "", "", "", this.pageSize, this.currentPage + 1);
    }
    this.updateStorage();
  }

  async onApplicationDateSubmit(form: any) {
    this.pageSize = 5;
    this.currentPage = 0;

    // Turn date strings into real date
    // Check that the from date is not bigger then the to date

    if(new Date(form.value.FromDate) > new Date(form.value.ToDate)) {
      this.notifiServ.openSnackbar("The to date can not be before the from date");
      return;
    }

    if (form.value.FromDate != '' || form.value.ToDate != '') {
      this.storageserv.setItem("date_of_application", JSON.stringify(form.value));

      const fromDate = new Date(form.value.FromDate).toLocaleDateString('en-CA');
      const toDate = new Date(form.value.ToDate).toLocaleDateString('en-CA');

      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", fromDate, toDate, "", "", this.pageSize, this.currentPage + 1);
      this.totalItems = this.candidateServ.resulstLength();

      this.searchByApplicationForm.get('FromDate')?.setValue(fromDate);
      this.searchByApplicationForm.get('ToDate')?.setValue(toDate);

      if (this.expandSearchPanel)
        this.expandSearchPanel = false;
    }
  }

  async onInterviewDateSubmit(form: any) {
    this.pageSize = 5;
    this.currentPage = 0;

    if(new Date(form.value.FromDate) > new Date(form.value.ToDate)) {
      this.notifiServ.openSnackbar("The to date can not be before the from date");
      return;
    }

    if (form.value.FromDate != '' || form.value.ToDate != '') {
      this.storageserv.setItem("date_of_interview", JSON.stringify(form.value));

      const fromDate = new Date(form.value.FromDate).toLocaleDateString('en-CA');
      const toDate = new Date(form.value.ToDate).toLocaleDateString('en-CA');

      this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", "", "", fromDate, toDate, this.pageSize, this.currentPage + 1);
      this.totalItems = this.candidateServ.resulstLength();

      this.searchByInterviewForm.get('FromDate')?.setValue(fromDate);
      this.searchByInterviewForm.get('ToDate')?.setValue(toDate);

      if (this.expandSearchPanel)
        this.expandSearchPanel = false;
    }
  }

  downloadFiles(id: number, fileName: string): void {
    this.candidateServ.DownloadFile(id).subscribe({
      next: (response: Blob) => {
        saveAs(response, fileName);
      }
    })
  }

  async removeCandidate(id: number){
      await this.candidateServ.DeleteCandidate(id);

      const pagingObj = this.storageserv.getItem("paging");

      if (pagingObj) {
        let paging = JSON.parse(pagingObj);

        this.dataSource.data = await this.candidateServ.fetchCandidateBySearchParameter("", "", "", "", "", "", paging.pageSize, paging.currentPage + 1);
        this.totalItems = this.candidateServ.resulstLength();

        const newPagingObj = {
            pageSize: paging.pageSize,
            currentPage: paging.currentPage,
            totalItems: this.totalItems
        }

        this.storageserv.setItem("stored_candidates", JSON.stringify(this.dataSource.data));
        this.storageserv.setItem("paging", JSON.stringify(newPagingObj));
      }
  }

  updateStorage(): void {
    this.totalItems = this.candidateServ.resulstLength();
    const pagingObj = {
      pageSize: this.pageSize,
      currentPage: this.currentPage,
      totalItems: this.totalItems
    }
    this.storageserv.setItem("stored_candidates", JSON.stringify(this.dataSource.data));
    this.storageserv.setItem("paging", JSON.stringify(pagingObj));
  }
  
  sentIDData(id: string) {
    this.router.navigate(["/home-page/search/update"], { queryParams: { data: JSON.stringify(id) } });
  }
}
