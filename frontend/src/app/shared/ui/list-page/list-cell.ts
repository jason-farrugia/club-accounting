import { Directive, inject, input, TemplateRef } from '@angular/core';

/** The content of one column of `app-list-page` where plain text is not enough. */
@Directive({ selector: 'ng-template[appListCell]' })
export class ListCell {
  /** The column's key. */
  readonly key = input.required<string>({ alias: 'appListCell' });
  readonly template = inject<TemplateRef<unknown>>(TemplateRef);
}
