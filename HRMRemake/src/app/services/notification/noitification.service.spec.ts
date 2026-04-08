import { TestBed } from '@angular/core/testing';

import { NoitificationService } from './noitification.service';

describe('NoitificationService', () => {
  let service: NoitificationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(NoitificationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
