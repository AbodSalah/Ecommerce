import { TestBed } from '@angular/core/testing';

import { CategoryFormService } from './categories-form.service';

describe('CategoriesFormService', () => {
  let service: CategoryFormService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CategoryFormService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
