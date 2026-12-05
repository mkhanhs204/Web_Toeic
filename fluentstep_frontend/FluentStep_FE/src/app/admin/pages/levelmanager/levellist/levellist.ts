import { Component, OnInit } from '@angular/core';
import { LevelService } from '../../../../core/services/level.service';
import { Level } from '../../../../core/models/level.model';
import { Router, RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-levellist',
  imports: [RouterOutlet, FormsModule, CommonModule],
  templateUrl: './levellist.html',
  styleUrls: ['./levellist.css']
})
export class Levellist implements OnInit {

  levels: Level[] = [];
  errorMessage: string = '';

  // Modal edit fields
  isEditModalOpen: boolean = false;
  editId!: number;
  editTitle: string = '';
  editDescription: string = '';
  editDifficulty!: number;
  editTargetScore: number = 0;
  editSortOrder!: number;
  originalSortOrder!: number;
  isActive = true;
  isSortLocked: boolean = false;
  lockedUpTo = 3;
  totalLevels = 0;

  constructor(private levelService: LevelService, private router: Router) { }

  ngOnInit(): void {
    this.loadLevels();
  }

  loadLevels(): void {
    this.levelService.getAll().subscribe({
      next: res => {
        // Active (true = 1) levels appear first, inactive (false = 0) appear last
        this.levels = res.sort((a, b) => Number(b.is_Active) - Number(a.is_Active));
        this.totalLevels = this.levels.length;
      },
      error: err => this.errorMessage = 'Error loading levels'
    });
  }

  restoreLevel(id?: number): void {
    if (!id) return;

    if (!confirm("Are you sure you want to restore this level?")) return;

    this.levelService.restore(id).subscribe({
      next: () => {
        alert('Level restored successfully!');
        this.loadLevels(); // reload list
      },
      error: err => alert('Restore failed!')
    });
  }

  addLevel(): void {
    this.router.navigate(['/admin/levels/addlevel']);
  }

  openEditModal(level: Level): void {
    this.editId = level.id!;
    this.editTitle = level.title;
    this.editDescription = level.description;
    this.editDifficulty = level.difficulty;
    this.editTargetScore = level.targetScore ?? 0;
    this.editSortOrder = level.sort_Order;
    this.originalSortOrder = level.sort_Order; // used to compare if user edits illegally

    this.isEditModalOpen = true;
  }

  closeEditModal(): void {
    this.isEditModalOpen = false;
    this.clearEditFields();
  }

  clearEditFields(): void {
    this.editId = 0;
    this.editTitle = '';
    this.editDescription = '';
    this.editDifficulty = 0;
    this.editTargetScore = 0;
    this.editSortOrder = 0;
  }

  saveEdit(): void {
    this.errorMessage = '';

    const editableStart = this.lockedUpTo + 1;

    // Validate title
    if (!this.editTitle || this.editTitle.trim() === '') {
      this.errorMessage = 'Title cannot be empty!';
      return;
    }

    if (this.editDifficulty < 1 || this.editDifficulty > 5) {
      this.errorMessage = 'Difficulty must be between 1 and 5!';
      return;
    }

    // Check if level belongs to locked region (1,2,3)
    if (this.originalSortOrder <= this.lockedUpTo && this.editSortOrder !== this.originalSortOrder) {
      this.errorMessage = `Level with sort ${this.originalSortOrder} cannot be edited!`;
      this.editSortOrder = this.originalSortOrder;
      return;
    }

    // Check range if level is editable
    if (this.originalSortOrder > this.lockedUpTo) {
      if (this.editSortOrder < editableStart || this.editSortOrder > this.totalLevels) {
        this.errorMessage = `Sort order must be between ${editableStart} and ${this.totalLevels}.`;
        return;
      }
    }

    const updatedLevel: Level = {
      id: this.editId,
      title: this.editTitle.trim(),
      description: this.editDescription,
      difficulty: this.editDifficulty,
      targetScore: this.editTargetScore,
      sort_Order: this.editSortOrder,
      is_Active: this.isActive
    };

    this.levelService.update(this.editId, updatedLevel).subscribe({
      next: res => {
        this.closeEditModal();
        this.loadLevels(); // reload immediately
      },
      error: err => {
        this.errorMessage = err.error?.message || 'Failed to update level';
      }
    });
  }

  deleteLevel(id?: number): void {
    if (!id) return;
    if (!confirm('Are you sure you want to delete this level?')) return;

    this.levelService.delete(id).subscribe({
      next: () => {
        this.loadLevels();
      },
      error: err => this.errorMessage = 'Error deleting level'
    });
  }
}
